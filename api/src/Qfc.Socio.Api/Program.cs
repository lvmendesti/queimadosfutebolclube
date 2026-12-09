using Microsoft.EntityFrameworkCore;
using Qfc.Socios;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHealthChecks();
builder.Services.AddDbContext<SociosDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Socios")
        ?? builder.Configuration["ConnectionStrings__Socios"]));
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
