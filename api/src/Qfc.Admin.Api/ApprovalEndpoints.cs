using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.EntityFrameworkCore;
using Qfc.Auditoria;
using Qfc.Compartilhado;
using Qfc.Socios;

namespace Qfc.Admin.Api;

public static class ApprovalEndpoints
{
    public static void MapApprovalEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/recadastramentos").RequireAuthorization("Secretaria");
        group.MapPost("/{id:guid}/aprovar", AprovarAsync);
        group.MapPost("/{id:guid}/aprovar/cancelar", CancelarAsync).RequireAuthorization("Administrador");
    }

    private static async Task<IResult> AprovarAsync(Guid id, AprovarRecadastramentoRequest request, SociosDbContext db, IFieldProtector protector, AssociadosClient associados, AuditoriaService auditoria, HttpContext context, IAntiforgery antiforgery, CancellationToken ct)
    {
        await antiforgery.ValidateRequestAsync(context);
        if (request.TipoTituloId == Guid.Empty || string.IsNullOrWhiteSpace(request.NumeroTitulo) || request.NumeroTitulo.Length > 40) return Results.UnprocessableEntity(new { codigo = "TITULO_INVALIDO", mensagem = "Tipo e número do título são obrigatórios." });
        var item = await db.Recadastramentos.Include(x => x.Titular).Include(x => x.Endereco).Include(x => x.Dependentes).SingleOrDefaultAsync(x => x.Id == id, ct); if (item is null) return Results.NotFound();
        if (item.Status is StatusRecadastramento.Aprovado or StatusRecadastramento.ConvertidoEmSocio) return Results.Ok(new { associadoId = item.AssociadoId });
        var usuario = context.User.FindFirstValue(ClaimTypes.NameIdentifier); if (!Guid.TryParse(usuario, out var usuarioId)) return Results.Unauthorized();
        var payload = item.AprovacaoEmAndamento == true && !string.IsNullOrWhiteSpace(item.AprovacaoPayloadCriptografado)
            ? JsonSerializer.Deserialize<AssociadoPayload>(protector.Unprotect(item.AprovacaoPayloadCriptografado))!
            : await CriarPayloadAsync(item, request, protector, ct);
        if (item.AprovacaoEmAndamento != true)
        {
            item.AprovacaoEmAndamento = true; item.AprovacaoChave = $"recadastramento:{id}"; item.AprovacaoTipoTituloId = request.TipoTituloId; item.AprovacaoNumeroTituloCriptografado = protector.Protect(request.NumeroTitulo.Trim()); item.AprovacaoPayloadCriptografado = protector.Protect(JsonSerializer.Serialize(payload)); item.UltimaFalhaAprovacao = null; item.UltimaFalhaAprovacaoEm = null; await db.SaveChangesAsync(ct);
        }
        try
        {
            var result = await associados.CriarAsync(payload, item.AprovacaoChave!, context.User, ct);
            var agora = DateTimeOffset.UtcNow; var statusAnterior = item.Status; item.AssociadoId = result.AssociadoId; item.Status = StatusRecadastramento.Aprovado; item.StatusAlteradoEm = agora; item.StatusObservacao = "Aprovado e associado criado."; item.AprovacaoEmAndamento = false; item.AprovacaoPayloadCriptografado = null; item.UltimaFalhaAprovacao = null; db.RecadastramentoHistoricos.Add(new RecadastramentoHistorico { Id = Guid.NewGuid(), RecadastramentoId = id, StatusAnterior = statusAnterior, StatusNovo = StatusRecadastramento.Aprovado, Tipo = "Aprovacao", Observacao = "Associado criado ou renovado na API de associados.", AlteradoPor = usuario, AlteradoEm = agora }); await db.SaveChangesAsync(ct); await auditoria.RegistrarAsync(context, "aprovacao_recadastramento", id.ToString(), ct); return Results.Ok(new { associadoId = result.AssociadoId });
        }
        catch (AssociadosApiException ex) when ((int)ex.Status is 409 or 422)
        {
            item.AprovacaoEmAndamento = false; item.AprovacaoPayloadCriptografado = null; item.AprovacaoChave = null; item.UltimaFalhaAprovacao = ex.Message; item.UltimaFalhaAprovacaoEm = DateTimeOffset.UtcNow; await db.SaveChangesAsync(ct); return Results.Json(new { codigo = ex.Codigo, mensagem = ex.Message }, statusCode: (int)ex.Status);
        }
        catch (AssociadosApiException ex)
        {
            item.UltimaFalhaAprovacao = ex.Message; item.UltimaFalhaAprovacaoEm = DateTimeOffset.UtcNow; await db.SaveChangesAsync(ct); return Results.Json(new { codigo = ex.Codigo, mensagem = ex.Message }, statusCode: (int)ex.Status);
        }
    }

    private static async Task<IResult> CancelarAsync(Guid id, SociosDbContext db, AssociadosClient associados, IFieldProtector protector, IAntiforgery antiforgery, HttpContext context, CancellationToken ct)
    {
        await antiforgery.ValidateRequestAsync(context); var item = await db.Recadastramentos.SingleOrDefaultAsync(x => x.Id == id, ct); if (item is null) return Results.NotFound(); if (item.AprovacaoEmAndamento != true) return Results.NoContent();
        var existe = await associados.VerificarIdempotenciaAsync(item.AprovacaoChave!, context.User, ct); if (existe) return Results.Conflict(new { codigo = "TENTATIVA_JA_PROCESSADA", mensagem = "A tentativa já foi processada na API de associados; tente aprovar novamente para sincronizar." });
        item.AprovacaoEmAndamento = false; item.AprovacaoChave = null; item.AprovacaoPayloadCriptografado = null; item.UltimaFalhaAprovacao = "Tentativa cancelada pelo administrador."; item.UltimaFalhaAprovacaoEm = DateTimeOffset.UtcNow; await db.SaveChangesAsync(ct); return Results.NoContent();
    }

    private static async Task<AssociadoPayload> CriarPayloadAsync(Recadastramento item, AprovarRecadastramentoRequest request, IFieldProtector protector, CancellationToken ct)
    {
        var cpf = Optional(protector, item.Titular.CpfCriptografado); if (string.IsNullOrWhiteSpace(cpf) || !CpfValido(Digitos(cpf))) throw new AssociadosApiException(System.Net.HttpStatusCode.UnprocessableEntity, "CPF_INVALIDO", "O CPF informado é inválido.");
        return new AssociadoPayload(item.Id, protector.Unprotect(item.Titular.NomeCriptografado), cpf, protector.Unprotect(item.Titular.DataNascimentoCriptografada), Optional(protector, item.Titular.EmailCriptografado), protector.Unprotect(item.Titular.TelefoneCriptografado), new { cep = protector.Unprotect(item.Endereco.CepCriptografado), logradouro = protector.Unprotect(item.Endereco.LogradouroCriptografado), numero = protector.Unprotect(item.Endereco.NumeroCriptografado), complemento = Optional(protector, item.Endereco.ComplementoCriptografado), bairro = protector.Unprotect(item.Endereco.BairroCriptografado), cidade = protector.Unprotect(item.Endereco.CidadeCriptografada), uf = protector.Unprotect(item.Endereco.UfCriptografada) }, request.TipoTituloId, request.NumeroTitulo.Trim(), item.Dependentes.Select(x => new DependentePayload(protector.Unprotect(x.NomeCriptografado), protector.Unprotect(x.DataNascimentoCriptografada), x.Parentesco)).ToArray(), item.Protocolo);
    }
    private static string? Optional(IFieldProtector p, string? value) => string.IsNullOrWhiteSpace(value) ? null : p.Unprotect(value);
    private static string Digitos(string value) => new(value.Where(char.IsDigit).ToArray());
    private static bool CpfValido(string cpf) { if (cpf.Length != 11 || cpf.Distinct().Count() == 1) return false; for (var i = 9; i <= 10; i++) { var sum = 0; for (var j = 0; j < i; j++) sum += (cpf[j] - '0') * (i + 1 - j); if (((sum * 10) % 11 % 10) != cpf[i] - '0') return false; } return true; }
}
public sealed record AprovarRecadastramentoRequest(Guid TipoTituloId, string NumeroTitulo);
