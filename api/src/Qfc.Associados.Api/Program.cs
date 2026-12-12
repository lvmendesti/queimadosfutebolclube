using System.Security.Cryptography;
using System.Text.Json;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.EntityFrameworkCore;
using MimeKit;
using Qfc.Associados;
using Qfc.Compartilhado;

var builder = WebApplication.CreateBuilder(args);
var connection = builder.Configuration["QFC_ASSOCIADOS_CONNECTION"] ?? builder.Configuration.GetConnectionString("Associados") ?? throw new InvalidOperationException("QFC_ASSOCIADOS_CONNECTION não configurada.");
builder.Services.AddDbContext<AssociadosDbContext>(o => o.UseNpgsql(connection));
builder.Services.AddSingleton<IFieldProtector>(_ => AesGcmFieldProtector.FromBase64(builder.Configuration["QFC_FIELD_ENCRYPTION_KEY"] ?? throw new InvalidOperationException("Chave AES não configurada."), builder.Configuration["QFC_FIELD_HMAC_KEY"] ?? throw new InvalidOperationException("Chave HMAC não configurada.")));
builder.Services.AddScoped<AssociadoService>();
builder.Services.AddHostedService<EmailOutboxWorker>();
builder.Services.AddHealthChecks()
    .AddDbContextCheck<AssociadosDbContext>("associados");
var app = builder.Build();
app.MapHealthChecks("/health").AllowAnonymous();
app.MapPost("/internal/auth/token", (TokenRequest request, IConfiguration config) =>
{
    if (!CryptographicOperations.FixedTimeEquals(System.Text.Encoding.UTF8.GetBytes(request.ClientSecret ?? ""), System.Text.Encoding.UTF8.GetBytes(config["QFC_SERVICE_CLIENT_SECRET"] ?? "")) || request.ClientId != config["QFC_SERVICE_CLIENT_ID"])
        return Results.Unauthorized();
    var token = ServiceToken.Create(request.ClientId, request.ActorId, request.ActorPerfil, config["QFC_SERVICE_AUTH_SIGNING_KEY"] ?? throw new InvalidOperationException("Chave de serviço não configurada."), TimeSpan.FromMinutes(5));
    return Results.Ok(new { accessToken = token, tokenType = "Bearer", expiresIn = 300 });
}).AllowAnonymous();

app.MapGet("/tipos-titulo", async (HttpContext http, AssociadosDbContext db, IConfiguration config, CancellationToken ct) =>
{
    if (!Auth(http, config, out _)) return Results.Unauthorized();
    return Results.Ok(await db.TiposTitulo.AsNoTracking().Where(x => x.Ativo).OrderBy(x => x.Nome).Select(x => new { x.Id, x.Codigo, x.Nome }).ToListAsync(ct));
});
app.MapGet("/internal/idempotencias/{chave}", async (string chave, HttpContext http, AssociadosDbContext db, IConfiguration config, CancellationToken ct) =>
{
    if (!Auth(http, config, out _)) return Results.Unauthorized();
    var item = await db.Idempotencias.AsNoTracking().SingleOrDefaultAsync(x => x.Chave == chave, ct); return item is null ? Results.NotFound() : Results.Ok(new { item.AssociadoId });
});
app.MapPost("/tipos-titulo", async (TipoTituloRequest request, HttpContext http, AssociadosDbContext db, IConfiguration config, CancellationToken ct) =>
{
    if (!AuthAdmin(http, config, out _)) return Results.Forbid();
    if (string.IsNullOrWhiteSpace(request.Codigo) || string.IsNullOrWhiteSpace(request.Nome)) return Results.UnprocessableEntity(new { codigo = "TIPO_INVALIDO", mensagem = "Código e nome são obrigatórios." });
    var now = DateTimeOffset.UtcNow; var item = new TipoTitulo { Id = Guid.NewGuid(), Codigo = request.Codigo.Trim(), Nome = request.Nome.Trim(), Ativo = true, CriadoEm = now, AtualizadoEm = now }; db.TiposTitulo.Add(item); await db.SaveChangesAsync(ct); return Results.Created($"/tipos-titulo/{item.Id}", new { item.Id, item.Codigo, item.Nome, item.Ativo });
});
app.MapPatch("/tipos-titulo/{id:guid}", async (Guid id, TipoTituloRequest request, HttpContext http, AssociadosDbContext db, IConfiguration config, CancellationToken ct) =>
{
    if (!AuthAdmin(http, config, out _)) return Results.Forbid(); var item = await db.TiposTitulo.FindAsync([id], ct); if (item is null) return Results.NotFound(); item.Codigo = request.Codigo.Trim(); item.Nome = request.Nome.Trim(); item.Ativo = request.Ativo; item.AtualizadoEm = DateTimeOffset.UtcNow; await db.SaveChangesAsync(ct); return Results.NoContent();
});
app.MapPost("/associados", async (AssociadoRequest request, HttpContext http, AssociadosDbContext db, AssociadoService service, IConfiguration config, CancellationToken ct) =>
{
    if (!Auth(http, config, out var claims)) return Results.Unauthorized();
    var chave = http.Request.Headers["Idempotency-Key"].ToString(); if (string.IsNullOrWhiteSpace(chave)) return Results.BadRequest(new { codigo = "IDEMPOTENCY_KEY_OBRIGATORIA", mensagem = "Idempotency-Key é obrigatória." });
    try { var result = await service.CriarOuRenovarAsync(request, chave, claims!.ActorId, ct); return result.Novo ? Results.Created($"/associados/{result.AssociadoId}", new { associadoId = result.AssociadoId }) : Results.Ok(new { associadoId = result.AssociadoId }); }
    catch (AssociadoBusinessException ex) { return Results.Json(new { codigo = ex.Codigo, mensagem = ex.Message }, statusCode: ex.StatusCode); }
});
app.MapGet("/associados/{id:guid}/emails", async (Guid id, HttpContext http, AssociadosDbContext db, IConfiguration config, CancellationToken ct) =>
{
    if (!Auth(http, config, out _)) return Results.Unauthorized(); return Results.Ok(await db.Emails.AsNoTracking().Where(x => x.AssociadoId == id).OrderByDescending(x => x.CriadoEm).Select(x => new { x.Id, x.Tipo, x.Status, x.Tentativas, x.CriadoEm, x.EnviadoEm, x.UltimoErro }).ToListAsync(ct));
});
app.MapPost("/associados/{id:guid}/emails/confirmacao/reenviar", async (Guid id, HttpContext http, AssociadosDbContext db, IFieldProtector protector, IConfiguration config, CancellationToken ct) =>
{
    if (!Auth(http, config, out _)) return Results.Unauthorized(); var associado = await db.Associados.Include(x => x.TipoTitulo).SingleOrDefaultAsync(x => x.Id == id, ct); if (associado is null) return Results.NotFound(); var email = associado.EmailCriptografado is null ? null : protector.Unprotect(associado.EmailCriptografado); if (string.IsNullOrWhiteSpace(email)) return Results.UnprocessableEntity(new { codigo = "EMAIL_AUSENTE", mensagem = "O associado não possui e-mail cadastrado." }); db.Emails.Add(EmailOutboxFactory.Criar(associado, email, protector)); await db.SaveChangesAsync(ct); return Results.Accepted();
});
app.Run();

static bool Auth(HttpContext http, IConfiguration config, out ServiceTokenClaims? claims) { claims = null; var value = http.Request.Headers.Authorization.ToString(); return value.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase) && ServiceToken.TryValidate(value[7..], config["QFC_SERVICE_AUTH_SIGNING_KEY"] ?? "", config["QFC_SERVICE_CLIENT_ID"] ?? "", out claims); }
static bool AuthAdmin(HttpContext http, IConfiguration config, out ServiceTokenClaims? claims) => Auth(http, config, out claims) && claims?.ActorPerfil == "Administrador";
public sealed record TokenRequest(string ClientId, string ClientSecret, string? ActorId = null, string? ActorPerfil = null);
public sealed record TipoTituloRequest(string Codigo, string Nome, bool Ativo = true);
public sealed record AssociadoRequest(Guid OrigemRecadastramentoId, string Nome, string? Cpf, string DataNascimento, string? Email, string Telefone, EnderecoRequest Endereco, Guid TipoTituloId, string NumeroTitulo, IReadOnlyCollection<DependenteRequest> Dependentes, string Protocolo);
public sealed record EnderecoRequest(string Cep, string Logradouro, string Numero, string? Complemento, string Bairro, string Cidade, string Uf);
public sealed record DependenteRequest(string Nome, string DataNascimento, string Parentesco);
