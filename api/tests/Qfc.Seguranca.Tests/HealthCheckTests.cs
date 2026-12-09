using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Qfc.Seguranca.Tests;

public sealed class HealthCheckTests
{
    [Fact]
    public async Task HealthCheckInicialDeveRetornarHealthy()
    {
        var services = new ServiceCollection();
        services.AddOptions();
        services.AddLogging();
        services.AddHealthChecks();
        using var provider = services.BuildServiceProvider();

        var result = await provider.GetRequiredService<HealthCheckService>().CheckHealthAsync();

        Assert.Equal(HealthStatus.Healthy, result.Status);
    }
}
