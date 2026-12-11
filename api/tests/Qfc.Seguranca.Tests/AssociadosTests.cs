using Microsoft.EntityFrameworkCore;
using Qfc.Associados;
using Qfc.Compartilhado;

namespace Qfc.Seguranca.Tests;

public sealed class AssociadosTests
{
    [Fact]
    public void TokenDeServicoExigeAudienceEAssinatura()
    {
        var token = ServiceToken.Create("qfc-recadastros", "usuario", "Administrador", "segredo-local", TimeSpan.FromMinutes(5));
        Assert.True(ServiceToken.TryValidate(token, "segredo-local", "qfc-recadastros", out var claims));
        Assert.Equal("usuario", claims!.ActorId);
        Assert.Equal("Administrador", claims.ActorPerfil);
        Assert.False(ServiceToken.TryValidate(token, "segredo-errado", "qfc-recadastros", out _));
        Assert.False(ServiceToken.TryValidate(token, "segredo-local", "outro-servico", out _));
    }

    [Fact]
    public void ModeloProtegeUnicidadeDeCpfETitulo()
    {
        var options = new DbContextOptionsBuilder<AssociadosDbContext>().UseNpgsql("Host=localhost;Database=teste").Options;
        using var db = new AssociadosDbContext(options);
        var associado = db.Model.FindEntityType(typeof(Associado))!;
        Assert.Contains(associado.GetIndexes(), x => x.IsUnique && x.Properties.Any(p => p.Name == nameof(Associado.CpfHmac)));
        Assert.Contains(associado.GetIndexes(), x => x.IsUnique && x.Properties.Select(p => p.Name).SequenceEqual([nameof(Associado.TipoTituloId), nameof(Associado.NumeroTitulo)]));
        var renovacoes = db.Model.FindEntityType(typeof(AssociadoRecadastramento))!;
        Assert.Contains(renovacoes.GetIndexes(), x => x.IsUnique && x.Properties.Single().Name == nameof(AssociadoRecadastramento.RecadastramentoId));
    }
}
