using System.Security.Cryptography;
using System.Globalization;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using System.Collections.Concurrent;

namespace Qfc.Admin.Api;

public interface ICanalCodigo
{
    CanalCodigo Tipo { get; }
    Task EnviarAsync(string destino, string codigo, CancellationToken cancellationToken);
}

public sealed class CanalEmail(IConfiguration configuration, ILogger<CanalEmail> logger) : ICanalCodigo
{
    public CanalCodigo Tipo => CanalCodigo.Email;

    public async Task EnviarAsync(string destino, string codigo, CancellationToken cancellationToken)
    {
        if (!bool.TryParse(configuration["QFC_EXTERNAL_MESSAGES_ENABLED"], out var enabled) || !enabled)
        {
            CodigoChannelLog.ExternalDisabled(logger);
            return;
        }
        var mensagem = new MimeMessage();
        mensagem.From.Add(MailboxAddress.Parse(configuration["QFC_SMTP_FROM"] ?? "Queimados FC <nao-responda@queimadosfutebolclube.com.br>"));
        mensagem.To.Add(MailboxAddress.Parse(destino));
        mensagem.Subject = "Seu código de acesso - Queimados FC";
        mensagem.Body = new TextPart("plain") { Text = $"Seu código de acesso é: {codigo}\nValidade: 5 minutos." };
        using var cliente = new SmtpClient();
        await cliente.ConnectAsync(configuration["QFC_SMTP_HOST"] ?? throw new InvalidOperationException("SMTP não configurado."), int.Parse(configuration["QFC_SMTP_PORT"] ?? "465", CultureInfo.InvariantCulture), SecureSocketOptions.SslOnConnect, cancellationToken);
        await cliente.AuthenticateAsync(configuration["QFC_SMTP_USER"] ?? throw new InvalidOperationException("Usuário SMTP não configurado."), configuration["QFC_SMTP_PASSWORD"] ?? throw new InvalidOperationException("Senha SMTP não configurada."), cancellationToken);
        await cliente.SendAsync(mensagem, cancellationToken);
        await cliente.DisconnectAsync(true, cancellationToken);
    }
}

public sealed class CanalWhatsApp(IConfiguration configuration, ILogger<CanalWhatsApp> logger) : ICanalCodigo
{
    public CanalCodigo Tipo => CanalCodigo.WhatsApp;
    public Task EnviarAsync(string destino, string codigo, CancellationToken cancellationToken)
    {
        if (!bool.TryParse(configuration["QFC_WHATSAPP_ENABLED"], out var enabled) || !enabled)
        {
            CodigoChannelLog.WhatsAppDisabled(logger);
            return Task.CompletedTask;
        }
        throw new NotSupportedException("Canal WhatsApp aguardando configuração da Meta Cloud API.");
    }
}

public static class CodigoLoginService
{
    public static string GerarCodigo() => RandomNumberGenerator.GetInt32(100000, 1000000).ToString(CultureInfo.InvariantCulture);
    public static string Hash(string codigo) => Convert.ToHexString(SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(codigo)));
    public static bool Igual(string codigo, string hash) => CryptographicOperations.FixedTimeEquals(Convert.FromHexString(Hash(codigo)), Convert.FromHexString(hash));
}

public static class CodigoRateLimiter
{
    private static readonly ConcurrentDictionary<Guid, Queue<DateTimeOffset>> Envios = new();
    public static bool PodeEnviar(Guid usuarioId)
    {
        var agora = DateTimeOffset.UtcNow;
        var fila = Envios.GetOrAdd(usuarioId, _ => new Queue<DateTimeOffset>());
        lock (fila)
        {
            while (fila.Count > 0 && fila.Peek() < agora.AddHours(-1)) fila.Dequeue();
            if (fila.Count >= 10 || fila.LastOrDefault() > agora.AddSeconds(-60)) return false;
            fila.Enqueue(agora); return true;
        }
    }

    public static bool UltimoCodigoPermite(DateTimeOffset? criadoEm, DateTimeOffset agora) => criadoEm is null || agora - criadoEm.Value >= TimeSpan.FromSeconds(60);
}

internal static partial class CodigoChannelLog
{
    [LoggerMessage(Level = LogLevel.Information, Message = "Envio externo de código desabilitado no ambiente local.")]
    public static partial void ExternalDisabled(ILogger logger);

    [LoggerMessage(Level = LogLevel.Information, Message = "Canal WhatsApp desabilitado.")]
    public static partial void WhatsAppDisabled(ILogger logger);
}
