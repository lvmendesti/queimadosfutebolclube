using System.Net.Mail;
using System.Security.Claims;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Qfc.Admin.Api;

public static class UsuarioEndpoints
{
    public static void MapUsuarioEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/usuarios").RequireAuthorization().RequireAuthorization("Administrador");
        group.MapGet("", async (AdminDbContext db, CancellationToken ct) => Results.Ok(await db.Usuarios.AsNoTracking().OrderBy(x => x.Nome).Select(x => new { x.Id, x.Nome, x.Email, x.Telefone, perfil = x.Perfil.ToString(), x.Ativo, x.DeveTrocarSenha, x.CriadoEm, x.UltimoAcessoEm }).ToListAsync(ct)));
        group.MapPost("", CriarAsync);
        group.MapPatch("/{id:guid}/ativo", AtivarAsync);
        group.MapPatch("/{id:guid}/perfil", PerfilAsync);
        group.MapPost("/{id:guid}/resetar-senha", ResetarSenhaAsync);
    }

    private static async Task<IResult> CriarAsync(CriarUsuarioRequest request, AdminDbContext db, IPasswordHasher<UsuarioAdmin> hasher, IAntiforgery antiforgery, HttpContext context, AuditoriaService auditoria, CancellationToken ct)
    {
        await antiforgery.ValidateRequestAsync(context);
        var email = request.Email.Trim().ToLowerInvariant();
        if (!EmailValido(email) || string.IsNullOrWhiteSpace(request.Nome) || request.Nome.Length > 120 || request.Telefone?.Length > 20 || !Enum.TryParse<PerfilAdmin>(request.Perfil, true, out var perfil) || await db.Usuarios.AnyAsync(x => x.Email == email, ct))
            return Results.ValidationProblem(new Dictionary<string, string[]> { ["usuario"] = ["Dados inválidos, perfil inválido ou e-mail já cadastrado."] }, statusCode: 422);
        var senha = Convert.ToBase64String(System.Security.Cryptography.RandomNumberGenerator.GetBytes(18)).TrimEnd('=');
        var usuario = new UsuarioAdmin { Id = Guid.NewGuid(), Nome = request.Nome.Trim(), Email = email, Telefone = request.Telefone?.Trim(), Perfil = perfil, CriadoEm = DateTimeOffset.UtcNow, Ativo = true, DeveTrocarSenha = true };
        usuario.SenhaHash = hasher.HashPassword(usuario, senha);
        db.Usuarios.Add(usuario);
        await db.SaveChangesAsync(ct);
        await auditoria.RegistrarAsync(context, "usuario_criado", usuario.Id.ToString(), ct);
        return Results.Ok(new { usuario.Id, senhaTemporaria = senha });
    }

    private static async Task<IResult> AtivarAsync(Guid id, bool ativo, AdminDbContext db, IAntiforgery antiforgery, HttpContext context, AuditoriaService auditoria, CancellationToken ct)
    {
        await antiforgery.ValidateRequestAsync(context);
        var usuario = await db.Usuarios.FindAsync([id], ct);
        if (usuario is null) return Results.NotFound();
        if (!ativo && id == CurrentUserId(context)) return Results.ValidationProblem(new Dictionary<string, string[]> { ["ativo"] = ["Não é permitido desativar o próprio usuário."] }, statusCode: 422);
        usuario.Ativo = ativo;
        await db.SaveChangesAsync(ct);
        await auditoria.RegistrarAsync(context, ativo ? "usuario_ativado" : "usuario_desativado", id.ToString(), ct);
        return Results.NoContent();
    }

    private static async Task<IResult> PerfilAsync(Guid id, AlterarPerfilRequest request, AdminDbContext db, IAntiforgery antiforgery, HttpContext context, AuditoriaService auditoria, CancellationToken ct)
    {
        await antiforgery.ValidateRequestAsync(context);
        if (!Enum.TryParse<PerfilAdmin>(request.Perfil, true, out var valor)) return Results.ValidationProblem(new Dictionary<string, string[]> { ["perfil"] = ["Perfil inválido."] }, statusCode: 422);
        var usuario = await db.Usuarios.FindAsync([id], ct);
        if (usuario is null) return Results.NotFound();
        if (id == CurrentUserId(context) && valor != PerfilAdmin.Administrador) return Results.ValidationProblem(new Dictionary<string, string[]> { ["perfil"] = ["Não é permitido rebaixar o próprio usuário."] }, statusCode: 422);
        usuario.Perfil = valor;
        await db.SaveChangesAsync(ct);
        await auditoria.RegistrarAsync(context, "perfil_usuario_alterado", id.ToString(), ct);
        return Results.NoContent();
    }

    private static async Task<IResult> ResetarSenhaAsync(Guid id, AdminDbContext db, IPasswordHasher<UsuarioAdmin> hasher, IAntiforgery antiforgery, HttpContext context, AuditoriaService auditoria, CancellationToken ct)
    {
        await antiforgery.ValidateRequestAsync(context);
        var usuario = await db.Usuarios.FindAsync([id], ct);
        if (usuario is null) return Results.NotFound();
        var senha = Convert.ToBase64String(System.Security.Cryptography.RandomNumberGenerator.GetBytes(18)).TrimEnd('=');
        usuario.SenhaHash = hasher.HashPassword(usuario, senha);
        usuario.DeveTrocarSenha = true;
        await db.SaveChangesAsync(ct);
        await auditoria.RegistrarAsync(context, "senha_usuario_resetada", id.ToString(), ct);
        return Results.Ok(new { senhaTemporaria = senha });
    }

    private static Guid CurrentUserId(HttpContext context) => Guid.Parse(context.User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    private static bool EmailValido(string email) { try { return new MailAddress(email).Address == email; } catch (FormatException) { return false; } }
}
