using System.Net;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.DataProtection;
using System.IO;
using System.Data.Common;
using Qfc.Compartilhado;
using Qfc.Auditoria;
using Qfc.Socios;
using Qfc.Admin.Api;

if (args.Length > 0 && args[0].Equals("criar-admin", StringComparison.OrdinalIgnoreCase))
{
    var ambienteComando = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");
    if (!string.Equals(ambienteComando, "Development", StringComparison.OrdinalIgnoreCase) && !string.Equals(ambienteComando, "LocalProd", StringComparison.OrdinalIgnoreCase))
        throw new InvalidOperationException("O comando criar-admin só pode ser executado em Development ou LocalProd.");
    await AdminBootstrapper.CriarAsync(args[1..]);
    return;
}

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHealthChecks()
    .AddDbContextCheck<AdminDbContext>("admin")
    .AddDbContextCheck<SociosDbContext>("socios")
    .AddDbContextCheck<AuditoriaDbContext>("auditoria");
var localProd = builder.Environment.IsEnvironment("LocalProd");
var keysPath = builder.Configuration["QFC_DATA_PROTECTION_KEYS_PATH"] ?? (localProd ? Path.Combine(AppContext.BaseDirectory, "keys") : "/keys");
Directory.CreateDirectory(keysPath);
builder.Services.AddDataProtection().PersistKeysToFileSystem(new DirectoryInfo(keysPath));
builder.Services.AddDbContext<AdminDbContext>(options => options.UseNpgsql(builder.Configuration["QFC_ADMIN_CONNECTION"] ?? builder.Configuration.GetConnectionString("Admin")));
builder.Services.AddDbContext<SociosDbContext>(options => options.UseNpgsql(builder.Configuration["QFC_SOCIOS_CONNECTION"] ?? builder.Configuration.GetConnectionString("Socios")));
builder.Services.AddDbContext<AuditoriaDbContext>(options => options.UseNpgsql(builder.Configuration["QFC_AUDITORIA_CONNECTION"] ?? builder.Configuration.GetConnectionString("Auditoria")));
builder.Services.AddSingleton<IFieldProtector>(_ => AesGcmFieldProtector.FromBase64(
    builder.Configuration["QFC_FIELD_ENCRYPTION_KEY"] ?? throw new InvalidOperationException("Chave AES não configurada."),
    builder.Configuration["QFC_FIELD_HMAC_KEY"] ?? throw new InvalidOperationException("Chave HMAC não configurada.")));
builder.Services.AddScoped<AuditoriaService>();
builder.Services.AddScoped<CanalEmail>();
builder.Services.AddScoped<CanalWhatsApp>();
builder.Services.AddHttpClient<AssociadosClient>(client => client.BaseAddress = new Uri(builder.Configuration["QFC_ASSOCIADOS_API_URL"] ?? throw new InvalidOperationException("QFC_ASSOCIADOS_API_URL não configurada.")));
builder.Services.AddSingleton<IPasswordHasher<UsuarioAdmin>, PasswordHasher<UsuarioAdmin>>();
builder.Services.AddAntiforgery(options =>
{
    options.HeaderName = "X-CSRF-TOKEN";
    options.Cookie.Name = "qfc_admin_csrf";
    options.Cookie.HttpOnly = false;
    options.Cookie.SecurePolicy = localProd ? CookieSecurePolicy.SameAsRequest : CookieSecurePolicy.Always;
    options.Cookie.SameSite = SameSiteMode.Strict;
});
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(options =>
{
    options.Cookie.Name = "qfc_admin_session";
    options.Cookie.HttpOnly = true;
    options.Cookie.SecurePolicy = localProd ? CookieSecurePolicy.SameAsRequest : CookieSecurePolicy.Always;
    options.Cookie.SameSite = SameSiteMode.Strict;
    options.ExpireTimeSpan = TimeSpan.FromMinutes(30);
    options.SlidingExpiration = true;
    options.LoginPath = "/api/auth/login";
    options.AccessDeniedPath = "/api/auth/negado";
    options.Events.OnRedirectToLogin = context => { context.Response.StatusCode = StatusCodes.Status401Unauthorized; return Task.CompletedTask; };
    options.Events.OnRedirectToAccessDenied = context => { context.Response.StatusCode = StatusCodes.Status403Forbidden; return Task.CompletedTask; };
    options.Events.OnValidatePrincipal = context =>
    {
        var issued = context.Principal?.FindFirstValue("session_started");
        if (!long.TryParse(issued, out var ticks) || DateTimeOffset.UtcNow - new DateTimeOffset(ticks, TimeSpan.Zero) > TimeSpan.FromHours(8))
            context.RejectPrincipal();
        return Task.CompletedTask;
    };
});
builder.Services.AddAuthorization(options =>
{
    var senhaTemporaria = new AuthorizationPolicyBuilder().RequireAuthenticatedUser().RequireAssertion(context =>
    {
        var http = context.Resource as HttpContext;
        var deveTrocar = bool.TryParse(context.User.FindFirstValue("deve_trocar_senha"), out var valor) && valor;
        return !deveTrocar || http is null || SenhaTemporariaPolicy.PodeAcessar(http.Request.Path);
    }).Build();
    options.DefaultPolicy = senhaTemporaria;
    options.FallbackPolicy = senhaTemporaria;
    options.AddPolicy("Administrador", p => p.RequireClaim(ClaimTypes.Role, nameof(PerfilAdmin.Administrador)));
    options.AddPolicy("Secretaria", p => p.RequireClaim(ClaimTypes.Role, nameof(PerfilAdmin.Secretaria), nameof(PerfilAdmin.Administrador)));
    options.AddPolicy("Diretoria", p => p.RequireClaim(ClaimTypes.Role, nameof(PerfilAdmin.Diretoria), nameof(PerfilAdmin.Administrador)));
    options.AddPolicy("ListaRecadastramentos", p => p.RequireClaim(ClaimTypes.Role, nameof(PerfilAdmin.Diretoria), nameof(PerfilAdmin.Secretaria), nameof(PerfilAdmin.Administrador)));
});
builder.Services.AddCors(options => options.AddPolicy("admin", policy =>
{
    var origin = builder.Configuration["QFC_ADMIN_ORIGIN"] ?? "https://admin.queimadosfutebolclube.com.br";
    policy.WithOrigins(origin).AllowAnyHeader().AllowAnyMethod().AllowCredentials();
}));
builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    options.KnownIPNetworks.Clear();
    options.KnownProxies.Clear();
    options.KnownIPNetworks.Add(System.Net.IPNetwork.Parse("172.30.0.0/24"));
});
if (builder.Environment.IsDevelopment())
{
    builder.Services.AddOpenApi();
}

var app = builder.Build();

if (localProd && builder.Configuration.GetValue("QFC_APPLY_MIGRATIONS", true))
{
    await using var scope = app.Services.CreateAsyncScope();
    var db = scope.ServiceProvider.GetRequiredService<SociosDbContext>();
    var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("LocalProdMigrations");
    var pendentes = (await db.Database.GetPendingMigrationsAsync()).ToArray();
    if (pendentes.Length == 0) LocalProdLog.NoPending(logger);
    foreach (var migration in pendentes) LocalProdLog.Applying(logger, migration);
    await db.Database.MigrateAsync();
}

app.UseForwardedHeaders();
app.UseCors("admin");
app.UseAuthentication();
app.Use(async (context, next) =>
{
    var trocaObrigatoria = context.User.Identity?.IsAuthenticated == true &&
        bool.TryParse(context.User.FindFirstValue("deve_trocar_senha"), out var deveTrocar) && deveTrocar;
    var permitido = SenhaTemporariaPolicy.PodeAcessar(context.Request.Path);
    if (trocaObrigatoria && !permitido)
    {
        context.Response.StatusCode = StatusCodes.Status403Forbidden;
        return;
    }
    await next();
});
app.UseAuthorization();
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapHealthChecks("/health").AllowAnonymous();
app.MapHealthChecks("/api/health").AllowAnonymous();
app.MapGet("/api/ambiente", (IWebHostEnvironment environment, IConfiguration configuration) =>
{
    var connection = configuration["QFC_ADMIN_CONNECTION"] ?? configuration.GetConnectionString("Admin") ?? string.Empty;
    var builderConnection = new DbConnectionStringBuilder { ConnectionString = connection };
    var host = builderConnection.TryGetValue("Host", out var hostValue) ? hostValue?.ToString() : null;
    var bancoLocal = host is "localhost" or "127.0.0.1" or "::1";
    return Results.Ok(new
    {
        ambiente = environment.EnvironmentName,
        banco = bancoLocal ? "local" : "remoto",
        aviso = environment.IsEnvironment("LocalProd") ? (bancoLocal ? "LOCAL → BANCO LOCAL" : "LOCAL → BANCO REMOTO") : null
    });
}).AllowAnonymous();
app.MapAuthEndpoints();
app.MapAdminRecadastramentoEndpoints();
app.MapApprovalEndpoints();
app.MapTipoTituloEndpoints();
app.MapAdminPainelEndpoints();
app.MapUsuarioEndpoints();

app.Run();

internal static partial class LocalProdLog
{
    [LoggerMessage(Level = LogLevel.Information, Message = "LocalProd: nenhuma migração pendente no banco de sócios.")]
    public static partial void NoPending(ILogger logger);

    [LoggerMessage(Level = LogLevel.Information, Message = "LocalProd: aplicando migração {Migration} no banco de sócios.")]
    public static partial void Applying(ILogger logger, string migration);
}
