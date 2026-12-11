namespace Qfc.Admin.Api;

public static class SenhaTemporariaPolicy
{
    public static bool PodeAcessar(string caminho)
    {
        return caminho.StartsWith("/api/auth/me", StringComparison.OrdinalIgnoreCase) ||
            caminho.StartsWith("/api/auth/trocar-senha", StringComparison.OrdinalIgnoreCase) ||
            caminho.StartsWith("/api/auth/logout", StringComparison.OrdinalIgnoreCase) ||
            caminho.StartsWith("/api/auth/csrf", StringComparison.OrdinalIgnoreCase);
    }
}
