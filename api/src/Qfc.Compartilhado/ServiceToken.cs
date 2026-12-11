using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace Qfc.Compartilhado;

public sealed record ServiceTokenClaims(string ClientId, string? ActorId, string? ActorPerfil, DateTimeOffset ExpiraEm);

public static class ServiceToken
{
    public static string Create(string clientId, string? actorId, string? actorPerfil, string secret, TimeSpan validade)
    {
        var header = Base64Url(JsonSerializer.SerializeToUtf8Bytes(new { alg = "HS256", typ = "JWT" }));
        var payload = Base64Url(JsonSerializer.SerializeToUtf8Bytes(new { client_id = clientId, actor_id = actorId, actor_perfil = actorPerfil, exp = DateTimeOffset.UtcNow.Add(validade).ToUnixTimeSeconds() }));
        return $"{header}.{payload}.{Sign($"{header}.{payload}", secret)}";
    }

    public static bool TryValidate(string? token, string secret, string audience, out ServiceTokenClaims? claims)
    {
        claims = null;
        if (string.IsNullOrWhiteSpace(token)) return false;
        var parts = token.Split('.');
        if (parts.Length != 3) return false;
        var expected = Sign($"{parts[0]}.{parts[1]}", secret);
        if (!CryptographicOperations.FixedTimeEquals(Encoding.ASCII.GetBytes(parts[2]), Encoding.ASCII.GetBytes(expected))) return false;
        try
        {
            using var json = JsonDocument.Parse(Base64UrlDecode(parts[1]));
            var root = json.RootElement;
            var clientId = root.GetProperty("client_id").GetString();
            var exp = root.GetProperty("exp").GetInt64();
            if (string.IsNullOrWhiteSpace(clientId) || DateTimeOffset.UtcNow.ToUnixTimeSeconds() >= exp) return false;
            if (!clientId.Equals(audience, StringComparison.Ordinal)) return false;
            claims = new ServiceTokenClaims(clientId, root.TryGetProperty("actor_id", out var actor) ? actor.GetString() : null, root.TryGetProperty("actor_perfil", out var perfil) ? perfil.GetString() : null, DateTimeOffset.FromUnixTimeSeconds(exp));
            return true;
        }
        catch (JsonException) { return false; }
    }

    private static string Sign(string value, string secret) => Base64Url(HMACSHA256.HashData(Encoding.UTF8.GetBytes(secret), Encoding.UTF8.GetBytes(value)));
    private static string Base64Url(byte[] bytes) => Convert.ToBase64String(bytes).TrimEnd('=').Replace('+', '-').Replace('/', '_');
    private static byte[] Base64UrlDecode(string value) => Convert.FromBase64String(value.Replace('-', '+').Replace('_', '/') + new string('=', (4 - value.Length % 4) % 4));
}
