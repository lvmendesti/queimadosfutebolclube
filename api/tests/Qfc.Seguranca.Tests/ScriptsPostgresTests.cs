using System.Text;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Qfc.Admin.Api;
using Qfc.Associados;
using Qfc.Auditoria;
using Qfc.Socios;
using Testcontainers.PostgreSql;

namespace Qfc.Seguranca.Tests;

public sealed class ScriptsPostgresTests : IAsyncLifetime
{
    private readonly PostgreSqlContainer _postgres = new PostgreSqlBuilder()
        .WithImage("postgres:17-alpine")
        .WithDatabase("postgres")
        .WithUsername("postgres")
        .WithPassword("postgres")
        .Build();

    public Task InitializeAsync() => _postgres.StartAsync();

    public async Task DisposeAsync() => await _postgres.DisposeAsync();

    [Fact]
    public async Task ScriptsCriamSchemasCompativeisComOsDbContexts()
    {
        await CriarBancoAsync("qfc_socios", "app_socios");
        await CriarBancoAsync("qfc_auditoria", "app_auditoria");

        await ExecutarScriptAsync("associados.sql", "postgres", "-v", "associados_password=associados");
        await ExecutarScriptAsync("admin.sql", "postgres", "-v", "admin_password=admin");
        await ExecutarScriptAsync("socios.sql", "qfc_socios");
        await ExecutarScriptAsync("auditoria.sql", "qfc_auditoria");

        await using (var associados = CriarContext<AssociadosDbContext>("qfc_associados", "app_associados", "associados"))
            Assert.Equal(2, await associados.TiposTitulo.CountAsync());

        await using (var admin = CriarContext<AdminDbContext>("qfc_admin", "app_admin", "admin"))
            Assert.Empty(await admin.Usuarios.ToListAsync());

        await using (var socios = CriarContext<SociosDbContext>("qfc_socios", "app_socios", "app_socios"))
            Assert.Empty(await socios.Recadastramentos.ToListAsync());

        await using (var auditoria = CriarContext<AuditoriaDbContext>("qfc_auditoria", "app_auditoria", "app_auditoria"))
            Assert.Empty(await auditoria.Eventos.ToListAsync());
    }

    private async Task CriarBancoAsync(string database, string role)
    {
        await using var connection = await OpenAsync("postgres", "postgres", "postgres");
        await using var roleCommand = connection.CreateCommand();
        roleCommand.CommandText = $"CREATE ROLE {role} LOGIN PASSWORD '{role}';";
        await roleCommand.ExecuteNonQueryAsync();

        await using var databaseCommand = connection.CreateCommand();
        databaseCommand.CommandText = $"CREATE DATABASE {database};";
        await databaseCommand.ExecuteNonQueryAsync();
    }

    private async Task ExecutarScriptAsync(string nome, string database, params string[] variables)
    {
        var caminho = EncontrarRepositorio();
        var script = await File.ReadAllTextAsync(Path.Combine(caminho, "infra", "postgres", "migracoes", nome));
        var payload = Convert.ToBase64String(Encoding.UTF8.GetBytes(script));
        var argumentos = string.Join(" ", variables.Select(x => $"-v {x}"));
        var comando = $"printf '%s' '{payload}' | base64 -d | psql -v ON_ERROR_STOP=1 -U postgres -d {database} {argumentos}";
        var resultado = await _postgres.ExecAsync(["sh", "-c", comando]);
        Assert.True(resultado.ExitCode == 0, $"{nome} falhou: {resultado.Stderr}");
    }

    private async Task<NpgsqlConnection> OpenAsync(string database, string user, string password)
    {
        var builder = new NpgsqlConnectionStringBuilder(_postgres.GetConnectionString())
        {
            Database = database,
            Username = user,
            Password = password
        };
        var connection = new NpgsqlConnection(builder.ConnectionString);
        await connection.OpenAsync();
        return connection;
    }

    private TContext CriarContext<TContext>(string database, string user, string password) where TContext : DbContext
    {
        var builder = new NpgsqlConnectionStringBuilder(_postgres.GetConnectionString())
        {
            Database = database,
            Username = user,
            Password = password
        };
        var options = new DbContextOptionsBuilder<TContext>().UseNpgsql(builder.ConnectionString).Options;
        return (TContext)Activator.CreateInstance(typeof(TContext), options)!;
    }

    private static string EncontrarRepositorio()
    {
        var diretorio = new DirectoryInfo(AppContext.BaseDirectory);
        while (diretorio is not null && !File.Exists(Path.Combine(diretorio.FullName, ".git", "HEAD")))
            diretorio = diretorio.Parent;
        return diretorio?.FullName ?? throw new DirectoryNotFoundException("Raiz do repositório não encontrada.");
    }
}
