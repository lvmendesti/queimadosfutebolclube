using Microsoft.EntityFrameworkCore;
using Qfc.Conteudo;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHealthChecks();
builder.Services.AddDbContext<ConteudoDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Conteudo")));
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
