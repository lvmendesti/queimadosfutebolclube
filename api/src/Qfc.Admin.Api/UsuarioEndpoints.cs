using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Qfc.Admin.Api;

public static class UsuarioEndpoints
{
    public static void MapUsuarioEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/usuarios").RequireAuthorization("Administrador");
        group.MapGet("", async (AdminDbContext db, CancellationToken ct) => Results.Ok(await db.Usuarios.AsNoTracking().OrderBy(x => x.Nome).Select(x => new { x.Id, x.Nome, x.Email, x.Telefone, perfil = x.Perfil.ToString(), x.Ativo, x.DeveTrocarSenha, x.CriadoEm }).ToListAsync(ct)));
        group.MapPost("", CriarAsync);
        group.MapPatch("/{id:guid}/ativo", AtivarAsync);
        group.MapPatch("/{id:guid}/perfil", PerfilAsync);
        group.MapPost("/{id:guid}/resetar-senha", ResetarSenhaAsync);
    }

    private static async Task<IResult> CriarAsync(UsuarioAdmin request, AdminDbContext db, IPasswordHasher<UsuarioAdmin> hasher, IAntiforgery antiforgery, HttpContext context, AuditoriaService auditoria, CancellationToken ct)
    {
        await antiforgery.ValidateRequestAsync(context);
        var email = request.Email.Trim().ToLowerInvariant();
        if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Nome) || await db.Usuarios.AnyAsync(x => x.Email == email, ct)) return Results.ValidationProblem(new Dictionary<string, string[]> { ["usuario"] = ["Dados inválidos ou e-mail já cadastrado."] }, statusCode: 422);
        var senha = Convert.ToBase64String(System.Security.Cryptography.RandomNumberGenerator.GetBytes(18)).TrimEnd('=');
        request.Id = Guid.NewGuid(); request.Email = email; request.CriadoEm = DateTimeOffset.UtcNow; request.SenhaHash = hasher.HashPassword(request, senha); request.Ativo = true; request.DeveTrocarSenha = true; db.Usuarios.Add(request); await db.SaveChangesAsync(ct); await auditoria.RegistrarAsync(context, "usuario_criado", request.Id.ToString(), ct); return Results.Ok(new { request.Id, senhaTemporaria = senha });
    }

    private static async Task<IResult> AtivarAsync(Guid id, bool ativo, AdminDbContext db, IAntiforgery antiforgery, HttpContext context, AuditoriaService auditoria, CancellationToken ct)
    {
        await antiforgery.ValidateRequestAsync(context); var usuario = await db.Usuarios.FindAsync([id], ct); if (usuario is null) return Results.NotFound(); usuario.Ativo = ativo; await db.SaveChangesAsync(ct); await auditoria.RegistrarAsync(context, ativo ? "usuario_ativado" : "usuario_desativado", id.ToString(), ct); return Results.NoContent();
    }

    private static async Task<IResult> PerfilAsync(Guid id, string perfil, AdminDbContext db, IAntiforgery antiforgery, HttpContext context, AuditoriaService auditoria, CancellationToken ct)
    {
        await antiforgery.ValidateRequestAsync(context); if (!Enum.TryParse<PerfilAdmin>(perfil, true, out var valor)) return Results.BadRequest(); var usuario = await db.Usuarios.FindAsync([id], ct); if (usuario is null) return Results.NotFound(); usuario.Perfil = valor; await db.SaveChangesAsync(ct); await auditoria.RegistrarAsync(context, "perfil_usuario_alterado", id.ToString(), ct); return Results.NoContent();
    }

    private static async Task<IResult> ResetarSenhaAsync(Guid id, AdminDbContext db, IPasswordHasher<UsuarioAdmin> hasher, IAntiforgery antiforgery, HttpContext context, AuditoriaService auditoria, CancellationToken ct)
    {
        await antiforgery.ValidateRequestAsync(context); var usuario = await db.Usuarios.FindAsync([id], ct); if (usuario is null) return Results.NotFound(); var senha = Convert.ToBase64String(System.Security.Cryptography.RandomNumberGenerator.GetBytes(18)).TrimEnd('='); usuario.SenhaHash = hasher.HashPassword(usuario, senha); usuario.DeveTrocarSenha = true; await db.SaveChangesAsync(ct); await auditoria.RegistrarAsync(context, "senha_usuario_resetada", id.ToString(), ct); return Results.Ok(new { senhaTemporaria = senha });
    }
}
