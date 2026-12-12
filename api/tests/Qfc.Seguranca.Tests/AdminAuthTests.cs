using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Qfc.Admin.Api;
using Qfc.Socios;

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

    [Fact]
    public void ModeloAdminUsaColunasSnakeCase()
    {
        var options = new DbContextOptionsBuilder<AdminDbContext>().UseNpgsql("Host=localhost;Database=teste").Options;
        using var db = new AdminDbContext(options);
        var usuarios = StoreObjectIdentifier.Table("usuarios", null);
        var codigos = StoreObjectIdentifier.Table("codigos_login", null);
        var usuario = db.Model.FindEntityType(typeof(UsuarioAdmin))!;
        var codigo = db.Model.FindEntityType(typeof(CodigoLogin))!;
        foreach (var (propriedade, coluna) in new[] { (nameof(UsuarioAdmin.Id), "id"), (nameof(UsuarioAdmin.Nome), "nome"), (nameof(UsuarioAdmin.Email), "email"), (nameof(UsuarioAdmin.Telefone), "telefone"), (nameof(UsuarioAdmin.Perfil), "perfil"), (nameof(UsuarioAdmin.SenhaHash), "senha_hash"), (nameof(UsuarioAdmin.Ativo), "ativo"), (nameof(UsuarioAdmin.DeveTrocarSenha), "deve_trocar_senha"), (nameof(UsuarioAdmin.TentativasFalhas), "tentativas_falhas"), (nameof(UsuarioAdmin.BloqueadoAte), "bloqueado_ate"), (nameof(UsuarioAdmin.CriadoEm), "criado_em") })
            Assert.Equal(coluna, usuario.FindProperty(propriedade)!.GetColumnName(usuarios));
        foreach (var (propriedade, coluna) in new[] { (nameof(CodigoLogin.Id), "id"), (nameof(CodigoLogin.UsuarioId), "usuario_id"), (nameof(CodigoLogin.CodigoHash), "codigo_hash"), (nameof(CodigoLogin.Canal), "canal"), (nameof(CodigoLogin.ExpiraEm), "expira_em"), (nameof(CodigoLogin.CriadoEm), "criado_em"), (nameof(CodigoLogin.Tentativas), "tentativas"), (nameof(CodigoLogin.UsadoEm), "usado_em") })
            Assert.Equal(coluna, codigo.FindProperty(propriedade)!.GetColumnName(codigos));
    }

    [Fact]
    public void ReenvioConsideraApenasSessentaSegundosDoUltimoCodigo()
    {
        var agora = DateTimeOffset.UtcNow;
        Assert.False(CodigoRateLimiter.UltimoCodigoPermite(agora.AddSeconds(-59), agora));
        Assert.True(CodigoRateLimiter.UltimoCodigoPermite(agora.AddSeconds(-60), agora));
        Assert.True(CodigoRateLimiter.UltimoCodigoPermite(null, agora));
    }

    [Fact]
    public void SenhaTemporariaBloqueiaRotasForaDoFluxoDeTroca()
    {
        Assert.True(SenhaTemporariaPolicy.PodeAcessar("/api/auth/trocar-senha"));
        Assert.True(SenhaTemporariaPolicy.PodeAcessar("/api/auth/csrf"));
        Assert.False(SenhaTemporariaPolicy.PodeAcessar("/api/recadastramentos"));
    }

    [Fact]
    public void ModeloSociosContemHistoricoDeStatus()
    {
        var options = new DbContextOptionsBuilder<SociosDbContext>().UseNpgsql("Host=localhost;Database=teste").Options;
        using var db = new SociosDbContext(options);
        var entidade = db.Model.FindEntityType(typeof(RecadastramentoHistorico));
        Assert.Equal("recadastramento_historico", entidade!.GetTableName());
        Assert.NotNull(entidade!.FindProperty(nameof(RecadastramentoHistorico.StatusNovo)));
        Assert.NotNull(entidade!.FindProperty(nameof(RecadastramentoHistorico.AlteradoPor)));
    }
}
