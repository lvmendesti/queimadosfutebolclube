using NetArchTest.Rules;
using Qfc.Financeiro;

namespace Qfc.Arquitetura.Tests;

public sealed class DependenciasTests
{
    [Fact]
    public void FinanceiroNaoDeveReferenciarSocios()
    {
        var result = Types
            .InAssembly(typeof(FinanceiroDbContext).Assembly)
            .ShouldNot()
            .HaveDependencyOn("Qfc.Socios")
            .GetResult();

        Assert.True(result.IsSuccessful, "Qfc.Financeiro não pode depender de Qfc.Socios.");
    }

    [Fact]
    public void DominiosNaoDevemReferenciarOutrosDominios()
    {
        var assemblies = new[]
        {
            typeof(Qfc.Conteudo.ConteudoDbContext).Assembly,
            typeof(Qfc.Socios.SociosDbContext).Assembly,
            typeof(Qfc.Financeiro.FinanceiroDbContext).Assembly,
            typeof(Qfc.Auditoria.AuditoriaDbContext).Assembly
        };

        var domainNames = new[] { "Qfc.Conteudo", "Qfc.Socios", "Qfc.Financeiro", "Qfc.Auditoria" };

        foreach (var assembly in assemblies)
        {
            var ownName = assembly.GetName().Name;
            var otherDomains = domainNames.Where(name => name != ownName).ToArray();
            var result = Types.InAssembly(assembly)
                .ShouldNot()
                .HaveDependencyOnAny(otherDomains)
                .GetResult();

            Assert.True(result.IsSuccessful, $"O domínio {assembly.GetName().Name} não pode depender de outro domínio.");
        }
    }
}
