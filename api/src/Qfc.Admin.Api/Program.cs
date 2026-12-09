using Microsoft.EntityFrameworkCore;
using Qfc.Auditoria;
using Qfc.Financeiro;
using Qfc.Socios;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHealthChecks();
builder.Services.AddDbContext<SociosDbContext>(options => options.UseNpgsql(builder.Configuration.GetConnectionString("Socios")));
builder.Services.AddDbContext<FinanceiroDbContext>(options => options.UseNpgsql(builder.Configuration.GetConnectionString("Financeiro")));
builder.Services.AddDbContext<AuditoriaDbContext>(options => options.UseNpgsql(builder.Configuration.GetConnectionString("Auditoria")));
if (builder.Environment.IsDevelopment())
{
    builder.Services.AddOpenApi();
}

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapHealthChecks("/health").AllowAnonymous();

app.Run();
