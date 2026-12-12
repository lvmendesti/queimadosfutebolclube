using System.Security.Cryptography;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace Qfc.Admin.Api;

public static class AdminBootstrapper
{
    public static async Task CriarAsync(string[] args)
    {
        var email = Valor(args, "--email");
        var nome = Valor(args, "--nome");
        var emailNormalizado = email.Trim().ToLowerInvariant();
        var ambiente = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Production";
        var configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: true)
            .AddJsonFile($"appsettings.{ambiente}.json", optional: true)
            .AddEnvironmentVariables()
            .Build();
        var connection = Obrigatoria(configuration, "QFC_ADMIN_CONNECTION", "ConnectionStrings:Admin");
        ValidarChave(Obrigatoria(configuration, "QFC_FIELD_ENCRYPTION_KEY"), 32, "QFC_FIELD_ENCRYPTION_KEY");
        ValidarChave(Obrigatoria(configuration, "QFC_FIELD_HMAC_KEY"), 32, "QFC_FIELD_HMAC_KEY");

        var options = new DbContextOptionsBuilder<AdminDbContext>().UseNpgsql(connection).Options;
        await using var db = new AdminDbContext(options);
        var hasher = new PasswordHasher<UsuarioAdmin>();
        var senha = Convert.ToBase64String(RandomNumberGenerator.GetBytes(18)).Replace("+", "A").Replace("/", "b").TrimEnd('=');
        var usuario = await db.Usuarios.SingleOrDefaultAsync(x => x.Email == emailNormalizado);
        if (usuario is null)
        {
            usuario = new UsuarioAdmin { Id = Guid.NewGuid(), Nome = nome, Email = emailNormalizado, Perfil = PerfilAdmin.Administrador, CriadoEm = DateTimeOffset.UtcNow };
            db.Usuarios.Add(usuario);
        }
        usuario.Nome = nome;
        usuario.SenhaHash = hasher.HashPassword(usuario, senha);
        usuario.Ativo = true;
        usuario.Perfil = PerfilAdmin.Administrador;
        usuario.DeveTrocarSenha = true;
        usuario.TentativasFalhas = 0;
        usuario.BloqueadoAte = null;
        await db.SaveChangesAsync();
        Console.WriteLine($"Administrador criado: {usuario.Email}");
        Console.WriteLine($"Senha temporária (exibida uma única vez): {senha}");
    }

    private static string Obrigatoria(IConfiguration configuration, params string[] nomes)
    {
        foreach (var nome in nomes)
        {
            var valor = configuration[nome];
            if (!string.IsNullOrWhiteSpace(valor)) return valor;
        }
        throw new InvalidOperationException($"Configuração obrigatória ausente: {string.Join(" ou ", nomes)}.");
    }

    private static void ValidarChave(string valor, int bytesEsperados, string nome)
    {
        try
        {
            if (Convert.FromBase64String(valor).Length != bytesEsperados) throw new FormatException();
        }
        catch (FormatException)
        {
            throw new InvalidOperationException($"{nome} deve ser Base64 com {bytesEsperados} bytes.");
        }
    }

    private static string Valor(string[] args, string nome)
    {
        var index = Array.IndexOf(args, nome);
        if (index < 0 || index + 1 >= args.Length || string.IsNullOrWhiteSpace(args[index + 1])) throw new ArgumentException($"Informe {nome}.");
        return args[index + 1];
    }
}
