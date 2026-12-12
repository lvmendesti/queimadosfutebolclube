using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using Microsoft.EntityFrameworkCore;
using Qfc.Compartilhado;
using Qfc.Socios;

namespace Qfc.Socio.Api;

public sealed class RecadastramentoEmailWorker(IServiceScopeFactory scopes, IConfiguration configuration, ILogger<RecadastramentoEmailWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try { await ProcessarAsync(stoppingToken); }
            catch (Exception ex) { logger.LogError(ex, "Falha no ciclo do outbox de e-mails de recadastramento."); }
            await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
        }
    }

    private async Task ProcessarAsync(CancellationToken ct)
    {
        await using var scope = scopes.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<SociosDbContext>();
        var protector = scope.ServiceProvider.GetRequiredService<IFieldProtector>();
        var email = await db.RecadastramentoEmails.Where(x => (x.Status == "Pendente" || x.Status == "Falhou") && x.Tentativas < 5).OrderBy(x => x.CriadoEm).FirstOrDefaultAsync(ct);
        if (email is null) return;
        email.Tentativas++;
        await db.SaveChangesAsync(ct);
        try
        {
            var destinatario = protector.Unprotect(email.DestinatarioCriptografado);
            var html = protector.Unprotect(email.ConteudoHtmlCriptografado);
            var texto = protector.Unprotect(email.ConteudoTextoCriptografado);
            var modo = configuration["QFC_EMAIL_MODE"] ?? "smtp";
            if (!string.Equals(modo, "console", StringComparison.OrdinalIgnoreCase) && !configuration.GetValue("QFC_EXTERNAL_MESSAGES_ENABLED", false))
            {
                logger.LogInformation("Envio externo de e-mail de recadastramento desabilitado; mantendo mensagem pendente.");
                email.Tentativas--;
                await db.SaveChangesAsync(ct);
                return;
            }
            if (string.Equals(modo, "console", StringComparison.OrdinalIgnoreCase))
            {
                logger.LogInformation("E-mail de desenvolvimento preparado para {Destinatario}. Assunto: {Assunto}\n{Conteudo}", destinatario, email.Assunto, texto);
            }
            else
            {
                await EnviarSmtpAsync(destinatario, email.Assunto, html, texto, ct);
            }
            email.Status = "Enviado";
            email.EnviadoEm = DateTimeOffset.UtcNow;
            email.UltimoErro = null;
        }
        catch (Exception ex)
        {
            email.Status = "Falhou";
            email.UltimoErro = ex.GetType().Name;
            logger.LogError(ex, "Falha ao enviar e-mail de confirmação do recadastramento.");
        }
        await db.SaveChangesAsync(ct);
    }

    private async Task EnviarSmtpAsync(string destinatario, string assunto, string html, string texto, CancellationToken ct)
    {
        var mensagem = new MimeMessage();
        mensagem.From.Add(MailboxAddress.Parse(configuration["QFC_SMTP_FROM"] ?? throw new InvalidOperationException("QFC_SMTP_FROM não configurado.")));
        mensagem.To.Add(MailboxAddress.Parse(destinatario));
        mensagem.Subject = assunto;
        mensagem.Body = new BodyBuilder { HtmlBody = html, TextBody = texto }.ToMessageBody();
        using var smtp = new SmtpClient();
        var porta = configuration.GetValue("QFC_SMTP_PORT", 465);
        await smtp.ConnectAsync(configuration["QFC_SMTP_HOST"] ?? throw new InvalidOperationException("QFC_SMTP_HOST não configurado."), porta, porta == 465 ? SecureSocketOptions.SslOnConnect : SecureSocketOptions.StartTls, ct);
        var usuario = configuration["QFC_SMTP_USER"];
        if (!string.IsNullOrWhiteSpace(usuario)) await smtp.AuthenticateAsync(usuario, configuration["QFC_SMTP_PASSWORD"] ?? string.Empty, ct);
        await smtp.SendAsync(mensagem, ct);
        await smtp.DisconnectAsync(true, ct);
    }
}
