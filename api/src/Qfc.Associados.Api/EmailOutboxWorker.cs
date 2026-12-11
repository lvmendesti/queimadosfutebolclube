using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.EntityFrameworkCore;
using MimeKit;
using Qfc.Associados;
using Qfc.Compartilhado;

public sealed class EmailOutboxWorker(IServiceScopeFactory scopes, IConfiguration config, ILogger<EmailOutboxWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = scopes.CreateScope(); var db = scope.ServiceProvider.GetRequiredService<AssociadosDbContext>(); var protector = scope.ServiceProvider.GetRequiredService<IFieldProtector>();
                var mensagens = await db.Emails.Where(x => x.Status == "Pendente" && x.AgendadoEm <= DateTimeOffset.UtcNow).OrderBy(x => x.CriadoEm).Take(10).ToListAsync(stoppingToken);
                foreach (var mensagem in mensagens) await EnviarAsync(mensagem, db, protector, stoppingToken);
            }
            catch (Exception ex) { logger.LogError(ex, "Falha ao processar outbox de e-mails."); }
            await Task.Delay(TimeSpan.FromSeconds(10), stoppingToken);
        }
    }
    private async Task EnviarAsync(EmailOutbox item, AssociadosDbContext db, IFieldProtector protector, CancellationToken ct)
    {
        item.Tentativas++;
        try
        {
            if (!bool.TryParse(config["QFC_EXTERNAL_MESSAGES_ENABLED"], out var enabled) || !enabled) { logger.LogInformation("Envio de confirmação desabilitado; mensagem mantida como pendente."); return; }
            var message = new MimeMessage(); message.From.Add(MailboxAddress.Parse(config["QFC_SMTP_FROM"] ?? "Queimados FC <nao-responda@queimadosfutebolclube.com.br>")); message.To.Add(MailboxAddress.Parse(protector.Unprotect(item.DestinatarioCriptografado))); message.Subject = item.Assunto; message.Body = new BodyBuilder { HtmlBody = protector.Unprotect(item.ConteudoHtmlCriptografado), TextBody = protector.Unprotect(item.ConteudoTextoCriptografado) }.ToMessageBody();
            using var smtp = new SmtpClient(); await smtp.ConnectAsync(config["QFC_SMTP_HOST"] ?? throw new InvalidOperationException("SMTP não configurado."), int.Parse(config["QFC_SMTP_PORT"] ?? "465", System.Globalization.CultureInfo.InvariantCulture), SecureSocketOptions.SslOnConnect, ct); await smtp.AuthenticateAsync(config["QFC_SMTP_USER"] ?? throw new InvalidOperationException("SMTP não configurado."), config["QFC_SMTP_PASSWORD"] ?? throw new InvalidOperationException("SMTP não configurado."), ct); await smtp.SendAsync(message, ct); await smtp.DisconnectAsync(true, ct); item.Status = "Enviado"; item.EnviadoEm = DateTimeOffset.UtcNow;
        }
        catch (Exception ex) { item.Status = "Falhou"; item.UltimoErro = "Falha no envio SMTP."; logger.LogWarning(ex, "Falha no envio de e-mail de confirmação."); }
        await db.SaveChangesAsync(ct);
    }
}
