using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.HttpOverrides;
using System.Threading.RateLimiting;
using Npgsql;
using Qfc.Compartilhado;
using Qfc.Socios;
using Qfc.Socio.Api;

var builder = WebApplication.CreateBuilder(args);

var sociosConnection = builder.Configuration.GetConnectionString("Socios")
    ?? builder.Configuration["ConnectionStrings__Socios"];
ValidarConfiguracao(builder, sociosConnection);
if (builder.Environment.IsProduction())
{
    var producaoConnection = new NpgsqlConnectionStringBuilder(sociosConnection)
    {
        SslMode = SslMode.Require
    };
    sociosConnection = producaoConnection.ConnectionString;
}

builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Services.AddProblemDetails();

builder.Services.AddHealthChecks();
builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    options.KnownIPNetworks.Clear();
    options.KnownProxies.Clear();
    options.KnownIPNetworks.Add(System.Net.IPNetwork.Parse("172.30.0.0/24"));
});
builder.Services.AddDbContext<SociosDbContext>(options =>
    options.UseNpgsql(sociosConnection));
builder.Services.AddScoped<RecadastramentoService>();
builder.Services.AddHostedService<RecadastramentoEmailWorker>();
builder.Services.AddSingleton<IFieldProtector>(_ => AesGcmFieldProtector.FromBase64(
    builder.Configuration["QFC_FIELD_ENCRYPTION_KEY"]
    ?? throw new InvalidOperationException("QFC_FIELD_ENCRYPTION_KEY não configurada."),
    builder.Configuration["QFC_FIELD_HMAC_KEY"]
    ?? throw new InvalidOperationException("QFC_FIELD_HMAC_KEY não configurada.")));
builder.Services.AddCors(options => options.AddPolicy("recadastramento", policy =>
{
    var origins = builder.Configuration["QFC_CORS_ALLOWED_ORIGIN"] is { Length: > 0 } origin
        ? [origin]
        : builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
    policy.WithOrigins(origins).AllowAnyHeader().AllowAnyMethod();
}));
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.AddPolicy("recadastramento", context => RateLimitPartition.GetFixedWindowLimiter(
        context.Connection.RemoteIpAddress?.ToString() ?? "desconhecido",
        _ => new FixedWindowRateLimiterOptions
        {
            PermitLimit = 10,
            Window = TimeSpan.FromMinutes(1),
            QueueLimit = 0
        }));
});
if (builder.Environment.IsDevelopment())
{
    builder.Services.AddOpenApi();
}

var app = builder.Build();

app.UseExceptionHandler(errorApp => errorApp.Run(async context =>
{
    context.Response.StatusCode = StatusCodes.Status500InternalServerError;
    context.Response.ContentType = "application/problem+json";
    await Results.Problem(
        statusCode: StatusCodes.Status500InternalServerError,
        title: "Não foi possível concluir a operação.",
        detail: "Ocorreu um erro interno. Tente novamente mais tarde.",
        extensions: new Dictionary<string, object?> { ["traceId"] = context.TraceIdentifier })
        .ExecuteAsync(context);
}));

app.UseForwardedHeaders();
app.UseCors();
app.UseRateLimiter();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapHealthChecks("/health").AllowAnonymous();
app.MapRecadastramentoEndpoints(
    builder.Configuration["QFC_PRIVACY_POLICY_VERSION"]
    ?? throw new InvalidOperationException("QFC_PRIVACY_POLICY_VERSION não configurada."));

app.Run();

static void ValidarConfiguracao(WebApplicationBuilder builder, string? sociosConnection)
{
    if (string.IsNullOrWhiteSpace(sociosConnection))
        throw new InvalidOperationException("ConnectionStrings__Socios/QFC_SOCIOS_CONNECTION é obrigatória.");
    if (!builder.Environment.IsProduction()) return;

    try
    {
        var parsed = new NpgsqlConnectionStringBuilder(sociosConnection);
        parsed.SslMode = SslMode.Require;
    }
    catch (Exception ex)
    {
        throw new InvalidOperationException("A connection string de produção do qfc_socios é inválida.", ex);
    }

    Exigir(builder.Configuration, "QFC_FIELD_ENCRYPTION_KEY");
    Exigir(builder.Configuration, "QFC_FIELD_HMAC_KEY");
    Exigir(builder.Configuration, "QFC_PRIVACY_POLICY_VERSION");
    var cors = Exigir(builder.Configuration, "QFC_CORS_ALLOWED_ORIGIN");
    if (!string.Equals(cors, "https://queimadosfutebolclube.com.br", StringComparison.OrdinalIgnoreCase))
        throw new InvalidOperationException("QFC_CORS_ALLOWED_ORIGIN deve ser https://queimadosfutebolclube.com.br em produção.");
    if (!builder.Configuration.GetValue("QFC_EXTERNAL_MESSAGES_ENABLED", false))
        throw new InvalidOperationException("QFC_EXTERNAL_MESSAGES_ENABLED deve ser true em produção.");
    if (!string.Equals(Exigir(builder.Configuration, "QFC_EMAIL_MODE"), "smtp", StringComparison.OrdinalIgnoreCase))
        throw new InvalidOperationException("QFC_EMAIL_MODE deve ser smtp em produção.");
    Exigir(builder.Configuration, "QFC_SMTP_HOST");
    Exigir(builder.Configuration, "QFC_SMTP_USER");
    Exigir(builder.Configuration, "QFC_SMTP_PASSWORD");
    Exigir(builder.Configuration, "QFC_SMTP_FROM");
    if (!int.TryParse(builder.Configuration["QFC_SMTP_PORT"], out var port) || port is < 1 or > 65535)
        throw new InvalidOperationException("QFC_SMTP_PORT deve ser uma porta válida em produção.");
}

static string Exigir(IConfiguration configuration, string name) =>
    !string.IsNullOrWhiteSpace(configuration[name])
        ? configuration[name]!
        : throw new InvalidOperationException($"{name} é obrigatória em produção.");
