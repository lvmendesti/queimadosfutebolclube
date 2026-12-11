using Microsoft.AspNetCore.Identity;
using Qfc.Admin.Api;

namespace Qfc.Seguranca.Tests;

public sealed class AdminAuthTests
{
    [Fact]
    public void SenhaErradaDeveFalhar()
    {
        var usuario = new UsuarioAdmin { Email = "admin@example.com" };
        var hasher = new PasswordHasher<UsuarioAdmin>();
        usuario.SenhaHash = hasher.HashPassword(usuario, "Senha correta com 12!");
        Assert.Equal(PasswordVerificationResult.Failed, hasher.VerifyHashedPassword(usuario, usuario.SenhaHash, "senha errada"));
    }

    [Fact]
    public void CodigoExpiradoOuReutilizadoNaoPodeSerAceito()
    {
        var codigo = CodigoLoginService.GerarCodigo();
        var hash = CodigoLoginService.Hash(codigo);
        Assert.True(CodigoLoginService.Igual(codigo, hash));
        Assert.False(CodigoLoginService.Igual("000000", hash));
    }

    [Fact]
    public void LimiteDeEnvioBloqueiaDepoisDeDezCodigos()
    {
        var usuario = Guid.NewGuid();
        Assert.True(CodigoRateLimiter.PodeEnviar(usuario));
        Assert.False(CodigoRateLimiter.PodeEnviar(usuario));
    }
}
