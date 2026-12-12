using System.Security.Claims;
using System.Security.Cryptography;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.EntityFrameworkCore;

namespace Qfc.Admin.Api;

public static class AuthEndpoints
{
    public static void MapAuthEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/auth");
        group.MapGet("/csrf", (HttpContext context, IAntiforgery antiforgery) =>
        {
            var tokens = antiforgery.GetAndStoreTokens(context);
            return Results.Ok(new { token = tokens.RequestToken });
        }).AllowAnonymous();
        group.MapPost("/login", LoginAsync).AllowAnonymous();
        group.MapPost("/verificar", VerificarAsync).AllowAnonymous();
        group.MapPost("/reenviar", ReenviarAsync).AllowAnonymous();
        group.MapPost("/trocar-senha", TrocarSenhaAsync).RequireAuthorization();
        group.MapPost("/logout", LogoutAsync).RequireAuthorization();
        group.MapGet("/me", (ClaimsPrincipal user) => Results.Ok(new UsuarioSessao(
            Guid.Parse(user.FindFirstValue(ClaimTypes.NameIdentifier)!), user.Identity!.Name!,
            Enum.Parse<PerfilAdmin>(user.FindFirstValue(ClaimTypes.Role)!),
            bool.Parse(user.FindFirstValue("deve_trocar_senha") ?? "false")))).RequireAuthorization();
    }

    private static async Task<IResult> LoginAsync(HttpContext context, LoginRequest request, AdminDbContext db, IPasswordHasher<UsuarioAdmin> hasher, AuditoriaService auditoria, CanalEmail canal, IAntiforgery antiforgery, IDataProtectionProvider protection, IWebHostEnvironment environment, IConfiguration configuration, CancellationToken ct)
    {
        await antiforgery.ValidateRequestAsync(context);
        var email = request.Email.Trim().ToLowerInvariant();
        var usuario = await db.Usuarios.SingleOrDefaultAsync(x => x.Email == email, ct);
        var senhaValida = usuario is not null && usuario.Ativo && (usuario.BloqueadoAte is null || usuario.BloqueadoAte <= DateTimeOffset.UtcNow) && hasher.VerifyHashedPassword(usuario, usuario.SenhaHash, request.Senha) != PasswordVerificationResult.Failed;
        if (!senhaValida)
        {
            if (usuario is not null)
            {
                usuario.TentativasFalhas++;
                if (usuario.TentativasFalhas >= 5) { usuario.BloqueadoAte = DateTimeOffset.UtcNow.AddMinutes(15); usuario.TentativasFalhas = 0; }
                await db.SaveChangesAsync(ct);
            }
            await auditoria.RegistrarAsync(context, "login_falha", cancellationToken: ct);
            return Results.Unauthorized();
        }

        usuario!.TentativasFalhas = 0;
        usuario.BloqueadoAte = null;
        usuario.UltimoAcessoEm = DateTimeOffset.UtcNow;
        var agora = DateTimeOffset.UtcNow;
        var semCodigoNoDesenvolvimento = (environment.IsDevelopment() || environment.IsEnvironment("LocalProd")) && configuration.GetValue("QFC_DEV_AUTH_NO_EMAIL", false);
        if (semCodigoNoDesenvolvimento)
        {
            await db.SaveChangesAsync(ct);
            await context.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, CriarPrincipal(usuario));
            await auditoria.RegistrarAsync(context, "login_ok", cancellationToken: ct);
            var csrfLocal = antiforgery.GetAndStoreTokens(context).RequestToken;
            return Results.Ok(new LoginResponse(false, usuario.DeveTrocarSenha, "Local", false, new UsuarioSessao(usuario.Id, usuario.Nome, usuario.Perfil, usuario.DeveTrocarSenha), csrfLocal));
        }
        var ultimo = await db.CodigosLogin.Where(x => x.UsuarioId == usuario.Id).OrderByDescending(x => x.CriadoEm).Select(x => (DateTimeOffset?)x.CriadoEm).FirstOrDefaultAsync(ct);
        if (!CodigoRateLimiter.PodeEnviar(usuario.Id) || !CodigoRateLimiter.UltimoCodigoPermite(ultimo, agora)) return Results.StatusCode(StatusCodes.Status429TooManyRequests);
        var codigo = CodigoLoginService.GerarCodigo();
        db.CodigosLogin.Add(new CodigoLogin { Id = Guid.NewGuid(), UsuarioId = usuario.Id, CodigoHash = CodigoLoginService.Hash(codigo), Canal = CanalCodigo.Email, CriadoEm = agora, ExpiraEm = agora.AddMinutes(5) });
        await db.SaveChangesAsync(ct);
        await canal.EnviarAsync(usuario.Email, codigo, ct);
        var pending = protection.CreateProtector("qfc-admin-pending").Protect($"{usuario.Id:N}|{agora.AddMinutes(5).ToUnixTimeSeconds()}");
        context.Response.Cookies.Append("qfc_admin_pending", pending, new CookieOptions { HttpOnly = true, Secure = true, SameSite = SameSiteMode.Strict, MaxAge = TimeSpan.FromMinutes(5), IsEssential = true });
        await auditoria.RegistrarAsync(context, "codigo_enviado", cancellationToken: ct);
        return Results.Ok(new LoginResponse(true, usuario.DeveTrocarSenha, "Email"));
    }

    private static async Task<IResult> VerificarAsync(HttpContext context, VerificarCodigoRequest request, AdminDbContext db, IAntiforgery antiforgery, IDataProtectionProvider protection, AuditoriaService auditoria, CancellationToken ct)
    {
        await antiforgery.ValidateRequestAsync(context);
        if (!TryReadPending(context, protection, out var usuarioId)) return Results.Unauthorized();
        var codigo = await db.CodigosLogin.Where(x => x.UsuarioId == usuarioId && x.UsadoEm == null).OrderByDescending(x => x.CriadoEm).FirstOrDefaultAsync(ct);
        if (codigo is null || codigo.ExpiraEm < DateTimeOffset.UtcNow || codigo.Tentativas >= 5 || !CodigoLoginService.Igual(request.Codigo, codigo.CodigoHash))
        {
            if (codigo is not null) { codigo.Tentativas++; await db.SaveChangesAsync(ct); }
            await auditoria.RegistrarAsync(context, "codigo_invalido", cancellationToken: ct);
            return Results.Unauthorized();
        }
        codigo.UsadoEm = DateTimeOffset.UtcNow;
        var usuario = await db.Usuarios.FindAsync([usuarioId], ct);
        if (usuario is null || !usuario.Ativo) return Results.Unauthorized();
        await db.SaveChangesAsync(ct);
        await context.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, CriarPrincipal(usuario));
        context.Response.Cookies.Delete("qfc_admin_pending");
        await auditoria.RegistrarAsync(context, "login_ok", cancellationToken: ct);
        var csrf = antiforgery.GetAndStoreTokens(context).RequestToken;
        return Results.Ok(new { sessao = new UsuarioSessao(usuario.Id, usuario.Nome, usuario.Perfil, usuario.DeveTrocarSenha), csrfToken = csrf });
    }

    private static async Task<IResult> ReenviarAsync(HttpContext context, AdminDbContext db, CanalEmail canal, IDataProtectionProvider protection, AuditoriaService auditoria, IAntiforgery antiforgery, CancellationToken ct)
    {
        await antiforgery.ValidateRequestAsync(context);
        if (!TryReadPending(context, protection, out var id)) return Results.Unauthorized();
        var usuario = await db.Usuarios.FindAsync([id], ct);
        var agora = DateTimeOffset.UtcNow;
        var ultimo = await db.CodigosLogin.Where(x => x.UsuarioId == id).OrderByDescending(x => x.CriadoEm).FirstOrDefaultAsync(ct);
        if (usuario is null || ultimo is not null && !CodigoRateLimiter.UltimoCodigoPermite(ultimo.CriadoEm, agora)) return Results.StatusCode(StatusCodes.Status429TooManyRequests);
        if (!CodigoRateLimiter.PodeEnviar(id)) return Results.StatusCode(StatusCodes.Status429TooManyRequests);
        var codigo = CodigoLoginService.GerarCodigo();
        foreach (var anterior in db.CodigosLogin.Where(x => x.UsuarioId == id && x.UsadoEm == null)) anterior.UsadoEm = agora;
        db.CodigosLogin.Add(new CodigoLogin { Id = Guid.NewGuid(), UsuarioId = id, CodigoHash = CodigoLoginService.Hash(codigo), Canal = CanalCodigo.Email, CriadoEm = agora, ExpiraEm = agora.AddMinutes(5) });
        await db.SaveChangesAsync(ct); await canal.EnviarAsync(usuario.Email, codigo, ct); await auditoria.RegistrarAsync(context, "codigo_enviado", cancellationToken: ct);
        return Results.Ok(new { codigoEnviado = true });
    }

    private static async Task<IResult> TrocarSenhaAsync(HttpContext context, TrocarSenhaRequest request, AdminDbContext db, IPasswordHasher<UsuarioAdmin> hasher, IAntiforgery antiforgery, AuditoriaService auditoria, CancellationToken ct)
    {
        await antiforgery.ValidateRequestAsync(context);
        var id = Guid.Parse(context.User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var usuario = await db.Usuarios.FindAsync([id], ct);
        if (usuario is null || request.NovaSenha.Length < 12 || hasher.VerifyHashedPassword(usuario, usuario.SenhaHash, request.SenhaAtual) == PasswordVerificationResult.Failed) return Results.BadRequest(new { mensagem = "Não foi possível trocar a senha." });
        usuario.SenhaHash = hasher.HashPassword(usuario, request.NovaSenha); usuario.DeveTrocarSenha = false; await db.SaveChangesAsync(ct);
        await context.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, CriarPrincipal(usuario));
        await auditoria.RegistrarAsync(context, "senha_trocada", usuario.Id.ToString(), ct);
        return Results.Ok(new { csrfToken = antiforgery.GetAndStoreTokens(context).RequestToken });
    }

    private static ClaimsPrincipal CriarPrincipal(UsuarioAdmin usuario) => new(new ClaimsIdentity([
        new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()), new Claim(ClaimTypes.Name, usuario.Nome),
        new Claim(ClaimTypes.Role, usuario.Perfil.ToString()), new Claim("deve_trocar_senha", usuario.DeveTrocarSenha.ToString()),
        new Claim("session_started", DateTimeOffset.UtcNow.Ticks.ToString(System.Globalization.CultureInfo.InvariantCulture))
    ], CookieAuthenticationDefaults.AuthenticationScheme));

    private static bool TryReadPending(HttpContext context, IDataProtectionProvider protection, out Guid usuarioId)
    {
        usuarioId = Guid.Empty;
        if (!context.Request.Cookies.TryGetValue("qfc_admin_pending", out var value)) return false;
        try
        {
            var data = protection.CreateProtector("qfc-admin-pending").Unprotect(value).Split('|');
            return data.Length == 2 && Guid.TryParse(data[0], out usuarioId) && long.TryParse(data[1], out var expira) && DateTimeOffset.UtcNow.ToUnixTimeSeconds() <= expira;
        }
        catch (CryptographicException) { return false; }
    }

    private static async Task<IResult> LogoutAsync(HttpContext context, IAntiforgery antiforgery, AuditoriaService auditoria, CancellationToken ct)
    {
        await antiforgery.ValidateRequestAsync(context); await auditoria.RegistrarAsync(context, "logout", cancellationToken: ct); await context.SignOutAsync(); return Results.NoContent();
    }
}
