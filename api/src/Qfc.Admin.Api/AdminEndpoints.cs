using System.Globalization;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Qfc.Auditoria;
using Qfc.Compartilhado;
using Qfc.Socios;

namespace Qfc.Admin.Api;

public static class AdminEndpoints
{
    public static void MapAdminRecadastramentoEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/recadastramentos").RequireAuthorization();
        group.MapGet("", ListarAsync).RequireAuthorization("ListaRecadastramentos");
        group.MapGet("/{id:guid}", DetalharAsync).RequireAuthorization("Secretaria");
        group.MapMethods("/{id:guid}/status", ["PATCH"], AlterarStatusAsync).RequireAuthorization("Secretaria");
        group.MapGet("/exportar.csv", ExportarAsync).RequireAuthorization("Administrador");
    }

    private static async Task<IResult> ListarAsync(SociosDbContext db, IFieldProtector protector, [AsParameters] RecadastramentoFiltro filtro, ClaimsPrincipal user, CancellationToken ct)
    {
        var query = db.Recadastramentos.AsNoTracking().Include(x => x.Titular).AsQueryable();
        if (Enum.TryParse<StatusRecadastramento>(filtro.Status, true, out var status)) query = query.Where(x => x.Status == status);
        if (filtro.De is not null) query = query.Where(x => x.RecebidoEm >= filtro.De);
        if (filtro.Ate is not null) query = query.Where(x => x.RecebidoEm < filtro.Ate.Value.AddDays(1));
        if (!string.IsNullOrWhiteSpace(filtro.Busca))
        {
            var busca = filtro.Busca.Trim();
            if (busca.StartsWith("QFC-", StringComparison.OrdinalIgnoreCase)) query = query.Where(x => x.Protocolo == busca);
            else
            {
                var valorBusca = new string(busca.Where(char.IsDigit).ToArray());
                var indice = protector.BlindIndex(valorBusca.Length is 10 or 11 or 14 ? valorBusca : busca);
                query = query.Where(x => x.Titular.CpfIndice == indice || x.Titular.EmailIndice == indice || x.Titular.TelefoneIndice == indice);
            }
        }
        var pagina = Math.Max(1, filtro.Pagina); var tamanho = Math.Clamp(filtro.Tamanho, 1, 100);
        var total = await query.CountAsync(ct);
        var itens = await query.OrderByDescending(x => x.RecebidoEm).Skip((pagina - 1) * tamanho).Take(tamanho).ToListAsync(ct);
        var restrito = user.IsInRole(nameof(PerfilAdmin.Diretoria)) && !user.IsInRole(nameof(PerfilAdmin.Administrador));
        return Results.Ok(new { pagina, tamanho, total, itens = itens.Select(x => new { x.Id, x.Protocolo, status = x.Status.ToString(), x.RecebidoEm, nome = restrito ? "***" : protector.Unprotect(x.Titular.NomeCriptografado), cpf = restrito ? MascararCpf(Optional(protector, x.Titular.CpfCriptografado) ?? "") : Optional(protector, x.Titular.CpfCriptografado), email = restrito ? MascararEmail(Optional(protector, x.Titular.EmailCriptografado) ?? "") : Optional(protector, x.Titular.EmailCriptografado), telefone = restrito ? Mascarar(protector.Unprotect(x.Titular.TelefoneCriptografado), 2) : protector.Unprotect(x.Titular.TelefoneCriptografado) }) });
    }

    private static async Task<IResult> DetalharAsync(Guid id, SociosDbContext db, IFieldProtector protector, AuditoriaService auditoria, HttpContext context, CancellationToken ct)
    {
        var item = await db.Recadastramentos.AsNoTracking().Include(x => x.Titular).Include(x => x.Endereco).Include(x => x.Dependentes).SingleOrDefaultAsync(x => x.Id == id, ct);
        if (item is null) return Results.NotFound();
        await auditoria.RegistrarAsync(context, "visualizacao_detalhe", id.ToString(), ct);
        return Results.Ok(new
        {
            item.Id, item.Protocolo, status = item.Status.ToString(), item.RecebidoEm, item.StatusAlteradoEm, item.StatusObservacao,
            titular = new { nome = protector.Unprotect(item.Titular.NomeCriptografado), dataNascimento = protector.Unprotect(item.Titular.DataNascimentoCriptografada), cpf = Optional(protector, item.Titular.CpfCriptografado), email = Optional(protector, item.Titular.EmailCriptografado), telefone = protector.Unprotect(item.Titular.TelefoneCriptografado), item.Titular.Whatsapp, titulo = Optional(protector, item.Titular.NumeroTituloCriptografado), item.Titular.CategoriaTitulo },
            endereco = new { cep = protector.Unprotect(item.Endereco.CepCriptografado), logradouro = protector.Unprotect(item.Endereco.LogradouroCriptografado), numero = protector.Unprotect(item.Endereco.NumeroCriptografado), complemento = Optional(protector, item.Endereco.ComplementoCriptografado), bairro = protector.Unprotect(item.Endereco.BairroCriptografado), cidade = protector.Unprotect(item.Endereco.CidadeCriptografada), uf = protector.Unprotect(item.Endereco.UfCriptografada) },
            dependentes = item.Dependentes.Select(x => new { nome = protector.Unprotect(x.NomeCriptografado), x.Parentesco, dataNascimento = protector.Unprotect(x.DataNascimentoCriptografada) })
        });
    }

    private static async Task<IResult> AlterarStatusAsync(Guid id, AlterarStatusRequest request, SociosDbContext db, AuditoriaService auditoria, HttpContext context, IAntiforgery antiforgery, CancellationToken ct)
    {
        await antiforgery.ValidateRequestAsync(context);
        if (!Enum.TryParse<StatusRecadastramento>(request.Status, true, out var status) || request.Observacao?.Length > 1000) return Results.ValidationProblem(new Dictionary<string, string[]> { ["status"] = ["Status inválido."] }, statusCode: 422);
        var item = await db.Recadastramentos.FindAsync([id], ct); if (item is null) return Results.NotFound();
        item.Status = status; item.StatusAlteradoEm = DateTimeOffset.UtcNow; item.StatusObservacao = request.Observacao?.Trim(); await db.SaveChangesAsync(ct); await auditoria.RegistrarAsync(context, "mudanca_status", id.ToString(), ct); return Results.NoContent();
    }

    private static async Task<IResult> ExportarAsync(SociosDbContext db, IFieldProtector protector, AuditoriaService auditoria, HttpContext context, CancellationToken ct)
    {
        var itens = await db.Recadastramentos.AsNoTracking().Include(x => x.Titular).OrderByDescending(x => x.RecebidoEm).ToListAsync(ct);
        var csv = new StringBuilder("protocolo,status,recebido_em,nome,email,telefone\n");
        foreach (var x in itens) csv.AppendLine(string.Join(',', Csv(x.Protocolo), Csv(x.Status.ToString()), Csv(x.RecebidoEm.ToString("O")), Csv(protector.Unprotect(x.Titular.NomeCriptografado)), Csv(Optional(protector, x.Titular.EmailCriptografado) ?? ""), Csv(protector.Unprotect(x.Titular.TelefoneCriptografado))));
        await auditoria.RegistrarAsync(context, "exportacao_recadastramentos", cancellationToken: ct);
        return Results.File(Encoding.UTF8.GetBytes(csv.ToString()), "text/csv", "recadastramentos.csv");
    }

    public static void MapAdminPainelEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/api/painel/resumo", async (SociosDbContext db, CancellationToken ct) => Results.Ok(new { porStatus = await db.Recadastramentos.AsNoTracking().GroupBy(x => x.Status).Select(x => new { status = x.Key.ToString(), total = x.Count() }).ToListAsync(ct), porDia = await db.Recadastramentos.AsNoTracking().GroupBy(x => x.RecebidoEm.Date).OrderBy(x => x.Key).Select(x => new { dia = x.Key, total = x.Count() }).ToListAsync(ct) })).RequireAuthorization().RequireAuthorization("Diretoria");
        endpoints.MapGet("/api/auditoria", async (AuditoriaDbContext db, CancellationToken ct) => Results.Ok(await db.Eventos.AsNoTracking().OrderByDescending(x => x.Quando).Take(200).ToListAsync(ct))).RequireAuthorization().RequireAuthorization("Administrador");
    }

    private static string? Optional(IFieldProtector protector, string? value) => string.IsNullOrWhiteSpace(value) ? null : protector.Unprotect(value);
    private static string Mascarar(string value, int visiveis) => value.Length <= visiveis ? new string('*', value.Length) : new string('*', value.Length - visiveis) + value[^visiveis..];
    private static string MascararEmail(string value) { var at = value.IndexOf('@'); return at < 1 ? "***" : $"***{value[at..]}"; }
    private static string MascararCpf(string value)
    {
        var digits = new string(value.Where(char.IsDigit).ToArray());
        return digits.Length == 11 ? $"***.***.***-{digits[^2..]}" : "***";
    }
    private static string Csv(string value) => $"\"{value.Replace("\"", "\"\"")}\"";
}
