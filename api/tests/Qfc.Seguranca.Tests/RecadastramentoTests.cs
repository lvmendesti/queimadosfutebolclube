using Qfc.Socios;

namespace Qfc.Seguranca.Tests;

public sealed class RecadastramentoTests
{
    [Fact]
    public void ProtocoloTemFormatoLegivelESequencial()
    {
        var primeiro = ProtocoloRecadastramento.Gerar(2026, 123);
        var segundo = ProtocoloRecadastramento.Gerar(2026, 124);

        Assert.Equal("QFC-2026-000123", primeiro);
        Assert.Equal("QFC-2026-000124", segundo);
        Assert.NotEqual(primeiro, segundo);
    }

    [Fact]
    public void ProtocoloSeparaASequenciaPorAno()
    {
        Assert.Equal("QFC-2026-000001", ProtocoloRecadastramento.Gerar(2026, 1));
        Assert.Equal("QFC-2027-000001", ProtocoloRecadastramento.Gerar(2027, 1));
    }
}
