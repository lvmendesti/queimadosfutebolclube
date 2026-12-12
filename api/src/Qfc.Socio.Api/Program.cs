using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.HttpOverrides;
using System.Threading.RateLimiting;
using Qfc.Compartilhado;
using Qfc.Socios;
using Qfc.Socio.Api;

var builder = WebApplication.CreateBuilder(args);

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
    options.UseNpgsql(builder.Configuration.GetConnectionString("Socios")
        ?? builder.Configuration["ConnectionStrings__Socios"]));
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
