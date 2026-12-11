using Qfc.Compartilhado;

namespace Qfc.Seguranca.Tests;

public sealed class FieldProtectorTests
{
    [Fact]
    public void CampoProtegidoNaoDeveSerIgualAoValorOriginal()
    {
        var protector = AesGcmFieldProtector.FromBase64(Convert.ToBase64String(new byte[32]), Convert.ToBase64String(new byte[32]));

        var protegido = protector.Protect("11999999999");

        Assert.NotEqual("11999999999", protegido);
        Assert.NotEqual(protegido, protector.Protect("11999999999"));
        Assert.Equal("11999999999", protector.Unprotect(protegido));
    }

    [Fact]
    public void IndiceCegoDeveSerDeterministicoECaseInsensitive()
    {
        var protector = AesGcmFieldProtector.FromBase64(Convert.ToBase64String(new byte[32]), Convert.ToBase64String(new byte[32]));

        Assert.Equal(protector.BlindIndex(" CPF "), protector.BlindIndex("cpf"));
    }
}
