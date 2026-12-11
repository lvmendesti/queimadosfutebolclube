using Microsoft.EntityFrameworkCore;
using System.Threading.RateLimiting;
using Qfc.Compartilhado;
using Qfc.Socios;
using Qfc.Socio.Api;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHealthChecks();
builder.Services.AddDbContext<SociosDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Socios")
        ?? builder.Configuration["ConnectionStrings__Socios"]));
builder.Services.AddScoped<RecadastramentoService>();
builder.Services.AddSingleton<IFieldProtector>(_ => AesGcmFieldProtector.FromBase64(
    builder.Configuration["Security:FieldEncryptionKey"]
    ?? builder.Configuration["QFC_FIELD_ENCRYPTION_KEY"]
    ?? throw new InvalidOperationException("QFC_FIELD_ENCRYPTION_KEY não configurada.")));
builder.Services.AddCors(options => options.AddPolicy("recadastramento", policy =>
{
    var origins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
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

app.UseCors();
app.UseRateLimiter();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapHealthChecks("/health").AllowAnonymous();
app.MapRecadastramentoEndpoints();

app.Run();
