using System.Security.Cryptography;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Qfc.Admin.Api;

public static class AdminBootstrapper
{
    public static async Task CriarAsync(string[] args)
    {
        var email = Valor(args, "--email");
        var nome = Valor(args, "--nome");
        var emailNormalizado = email.Trim().ToLowerInvariant();
        var connection = Environment.GetEnvironmentVariable("QFC_ADMIN_CONNECTION") ?? throw new InvalidOperationException("QFC_ADMIN_CONNECTION não configurada.");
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
        usuario.SenhaHash = hasher.HashPassword(usuario, senha); usuario.Ativo = true; usuario.DeveTrocarSenha = true;
        await db.SaveChangesAsync();
        Console.WriteLine($"Administrador criado: {usuario.Email}");
        Console.WriteLine($"Senha temporária (exibida uma única vez): {senha}");
    }

    private static string Valor(string[] args, string nome)
    {
        var index = Array.IndexOf(args, nome);
        if (index < 0 || index + 1 >= args.Length || string.IsNullOrWhiteSpace(args[index + 1])) throw new ArgumentException($"Informe {nome}.");
        return args[index + 1];
    }
}
