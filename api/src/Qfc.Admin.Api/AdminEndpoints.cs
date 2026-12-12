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
        group.MapGet("/{id:guid}/historico", HistoricoAsync).RequireAuthorization("Secretaria");
        group.MapMethods("/{id:guid}", ["PATCH"], EditarAsync).RequireAuthorization("Secretaria");
        group.MapMethods("/{id:guid}/status", ["PATCH"], AlterarStatusAsync).RequireAuthorization("Secretaria");
        group.MapGet("/exportar.csv", ExportarAsync).RequireAuthorization("Administrador");
    }

    private static async Task<IResult> HistoricoAsync(Guid id, SociosDbContext db, AdminDbContext admin, CancellationToken ct)
    {
        var existe = await db.Recadastramentos.AsNoTracking().AnyAsync(x => x.Id == id, ct);
        if (!existe) return Results.NotFound();

        var registros = await db.RecadastramentoHistoricos.AsNoTracking()
            .Where(x => x.RecadastramentoId == id)
            .OrderByDescending(x => x.AlteradoEm)
            .ToListAsync(ct);
        var ids = registros.Select(x => x.AlteradoPor).Where(x => !string.IsNullOrWhiteSpace(x)).Distinct().ToArray();
        var usuarios = await admin.Usuarios.AsNoTracking()
            .Where(x => ids.Contains(x.Id.ToString()))
            .ToDictionaryAsync(x => x.Id.ToString(), x => x.Nome, ct);

        return Results.Ok(registros.Select(x => new
        {
            x.Id,
            x.Tipo,
            x.CamposAlterados,
            statusAnterior = x.StatusAnterior.HasValue ? x.StatusAnterior.Value.ToString() : null,
            statusNovo = x.StatusNovo.ToString(),
            x.Observacao,
            usuario = x.AlteradoPor is not null && usuarios.TryGetValue(x.AlteradoPor, out var nome)
                ? nome
                : x.AlteradoPor == "sistema" ? "Sistema" : "Usuário não identificado",
            usuarioId = x.AlteradoPor,
            x.AlteradoEm
        }));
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
                var nomeIndice = protector.BlindIndex(Normalizar(busca));
                query = query.Where(x => x.Titular.CpfIndice == indice || x.Titular.EmailIndice == indice || x.Titular.TelefoneIndice == indice || x.Titular.NomeIndice == nomeIndice);
            }
        }
        var pagina = Math.Max(1, filtro.Pagina); var tamanho = Math.Clamp(filtro.Tamanho, 1, 100);
        var total = await query.CountAsync(ct);
        var itens = await query.OrderByDescending(x => x.RecebidoEm).Skip((pagina - 1) * tamanho).Take(tamanho).ToListAsync(ct);
        var restrito = user.IsInRole(nameof(PerfilAdmin.Diretoria)) && !user.IsInRole(nameof(PerfilAdmin.Administrador));
        return Results.Ok(new { pagina, tamanho, total, itens = itens.Select(x => new { x.Id, x.Protocolo, status = x.Status.ToString(), x.RecebidoEm, nome = restrito ? "***" : protector.Unprotect(x.Titular.NomeCriptografado), cpf = restrito ? MascararCpf(Optional(protector, x.Titular.CpfCriptografado) ?? "") : Optional(protector, x.Titular.CpfCriptografado), email = restrito ? MascararEmail(Optional(protector, x.Titular.EmailCriptografado) ?? "") : Optional(protector, x.Titular.EmailCriptografado), telefone = restrito ? Mascarar(protector.Unprotect(x.Titular.TelefoneCriptografado), 2) : protector.Unprotect(x.Titular.TelefoneCriptografado) }) });
    }

    private static async Task<IResult> DetalharAsync(Guid id, SociosDbContext db, AdminDbContext admin, IFieldProtector protector, AuditoriaService auditoria, HttpContext context, CancellationToken ct)
    {
        var item = await db.Recadastramentos.AsNoTracking().Include(x => x.Titular).Include(x => x.Endereco).Include(x => x.Dependentes).Include(x => x.Historico).SingleOrDefaultAsync(x => x.Id == id, ct);
        if (item is null) return Results.NotFound();
        await auditoria.RegistrarAsync(context, "visualizacao_detalhe", id.ToString(), ct);
        var usuarioIds = item.Historico.Select(x => x.AlteradoPor).Where(x => !string.IsNullOrWhiteSpace(x)).Distinct().ToArray();
        var usuarios = await admin.Usuarios.AsNoTracking().Where(x => usuarioIds.Contains(x.Id.ToString())).ToDictionaryAsync(x => x.Id.ToString(), x => x.Nome, ct);
        return Results.Ok(new
        {
            item.Id, item.Protocolo, status = item.Status.ToString(), item.RecebidoEm, item.StatusAlteradoEm, item.StatusObservacao, item.AssociadoId, item.AprovacaoTipoTituloId, aprovacaoEmAndamento = item.AprovacaoEmAndamento == true, aprovacaoNumeroTitulo = Optional(protector, item.AprovacaoNumeroTituloCriptografado), ultimaFalhaAprovacao = item.UltimaFalhaAprovacao, observacaoInterna = Optional(protector, item.ObservacoesInternasCriptografada),
            titular = new { nome = protector.Unprotect(item.Titular.NomeCriptografado), dataNascimento = protector.Unprotect(item.Titular.DataNascimentoCriptografada), cpf = Optional(protector, item.Titular.CpfCriptografado), email = Optional(protector, item.Titular.EmailCriptografado), telefone = protector.Unprotect(item.Titular.TelefoneCriptografado), item.Titular.Whatsapp, titulo = Optional(protector, item.Titular.NumeroTituloCriptografado), item.Titular.CategoriaTitulo },
            endereco = new { cep = protector.Unprotect(item.Endereco.CepCriptografado), logradouro = protector.Unprotect(item.Endereco.LogradouroCriptografado), numero = protector.Unprotect(item.Endereco.NumeroCriptografado), complemento = Optional(protector, item.Endereco.ComplementoCriptografado), bairro = protector.Unprotect(item.Endereco.BairroCriptografado), cidade = protector.Unprotect(item.Endereco.CidadeCriptografada), uf = protector.Unprotect(item.Endereco.UfCriptografada) },
            dependentes = item.Dependentes.Select(x => new { nome = protector.Unprotect(x.NomeCriptografado), x.Parentesco, dataNascimento = protector.Unprotect(x.DataNascimentoCriptografada) }),
            incompleto = new { campos = CamposObrigatoriosAusentes(item, protector) },
            possivelDuplicidade = new { cpf = item.Titular.CpfIndice is not null && await db.RecadastramentoTitulares.AnyAsync(x => x.RecadastramentoId != id && x.CpfIndice == item.Titular.CpfIndice, ct), email = item.Titular.EmailIndice is not null && await db.RecadastramentoTitulares.AnyAsync(x => x.RecadastramentoId != id && x.EmailIndice == item.Titular.EmailIndice, ct) },
            historico = item.Historico.OrderByDescending(x => x.AlteradoEm).Select(x => new { x.Id, x.Tipo, x.CamposAlterados, statusAnterior = x.StatusAnterior.HasValue ? x.StatusAnterior.Value.ToString() : null, statusNovo = x.StatusNovo.ToString(), x.Observacao, usuario = x.AlteradoPor is not null && usuarios.TryGetValue(x.AlteradoPor, out var nome) ? nome : x.AlteradoPor == "sistema" ? "Sistema" : "Usuário não identificado", usuarioId = x.AlteradoPor, x.AlteradoEm })
        });
    }

    private static async Task<IResult> AlterarStatusAsync(Guid id, AlterarStatusRequest request, SociosDbContext db, AuditoriaService auditoria, HttpContext context, IAntiforgery antiforgery, CancellationToken ct)
    {
        await antiforgery.ValidateRequestAsync(context);
        if (!Enum.TryParse<StatusRecadastramento>(request.Status, true, out var status) || status == StatusRecadastramento.Aprovado || request.Observacao?.Length > 1000 || ((status is StatusRecadastramento.SolicitarCorrecao or StatusRecadastramento.Rejeitado) && string.IsNullOrWhiteSpace(request.Observacao))) return Results.ValidationProblem(new Dictionary<string, string[]> { ["status"] = ["Status inválido, aprovação deve usar a ação de aprovação, ou observação obrigatória."] }, statusCode: 422);
        var item = await db.Recadastramentos.FindAsync([id], ct); if (item is null) return Results.NotFound();
        if (item.AprovacaoEmAndamento == true) return Results.Conflict(new { codigo = "APROVACAO_EM_ANDAMENTO", mensagem = "A edição está bloqueada enquanto a aprovação aguarda resposta." });
        var usuarioId = context.User.FindFirstValue(ClaimTypes.NameIdentifier); if (string.IsNullOrWhiteSpace(usuarioId)) return Results.Unauthorized();
        var anterior = item.Status; var agora = DateTimeOffset.UtcNow; item.Status = status; item.StatusAlteradoEm = agora; item.StatusObservacao = request.Observacao?.Trim(); db.RecadastramentoHistoricos.Add(new RecadastramentoHistorico { Id = Guid.NewGuid(), RecadastramentoId = id, StatusAnterior = anterior, StatusNovo = status, Observacao = item.StatusObservacao, AlteradoPor = usuarioId, AlteradoEm = agora }); await db.SaveChangesAsync(ct); await auditoria.RegistrarAsync(context, "mudanca_status", id.ToString(), ct); return Results.NoContent();
    }

    private static async Task<IResult> EditarAsync(Guid id, EditarRecadastramentoRequest request, SociosDbContext db, IFieldProtector protector, AuditoriaService auditoria, HttpContext context, IAntiforgery antiforgery, CancellationToken ct)
    {
        await antiforgery.ValidateRequestAsync(context);
        var usuarioId = context.User.FindFirstValue(ClaimTypes.NameIdentifier); if (string.IsNullOrWhiteSpace(usuarioId)) return Results.Unauthorized();
        var item = await db.Recadastramentos.Include(x => x.Titular).Include(x => x.Endereco).SingleOrDefaultAsync(x => x.Id == id, ct); if (item is null) return Results.NotFound();
        if (item.AprovacaoEmAndamento == true) return Results.Conflict(new { codigo = "APROVACAO_EM_ANDAMENTO", mensagem = "A edição está bloqueada enquanto a aprovação aguarda resposta." });
        var alterados = new List<string>();
        Atualizar(item.Titular.NomeCriptografado, request.Nome, protector, value => { item.Titular.NomeCriptografado = protector.Protect(value); item.Titular.NomeIndice = protector.BlindIndex(Normalizar(value)); alterados.Add("nome"); });
        AtualizarOpcional(item.Titular.CpfCriptografado, request.Cpf, protector, value => { item.Titular.CpfCriptografado = OptionalProtect(protector, value); item.Titular.CpfIndice = OptionalIndex(protector, value); alterados.Add("cpf"); });
        AtualizarOpcional(item.Titular.EmailCriptografado, request.Email, protector, value => { item.Titular.EmailCriptografado = OptionalProtect(protector, value); item.Titular.EmailIndice = OptionalIndex(protector, value); alterados.Add("email"); });
        Atualizar(item.Titular.TelefoneCriptografado, request.Telefone, protector, value => { item.Titular.TelefoneCriptografado = protector.Protect(value); item.Titular.TelefoneIndice = protector.BlindIndex(value); alterados.Add("telefone"); });
        AtualizarOpcional(item.Titular.NumeroTituloCriptografado, request.NumeroTitulo, protector, value => { item.Titular.NumeroTituloCriptografado = OptionalProtect(protector, value); alterados.Add("titulo"); });
        if (request.CategoriaTitulo is not null && !string.Equals(item.Titular.CategoriaTitulo, request.CategoriaTitulo.Trim(), StringComparison.Ordinal)) { item.Titular.CategoriaTitulo = request.CategoriaTitulo.Trim(); alterados.Add("categoria_titulo"); }
        Atualizar(item.Endereco.CepCriptografado, request.Cep, protector, value => { item.Endereco.CepCriptografado = protector.Protect(value); alterados.Add("cep"); });
        Atualizar(item.Endereco.LogradouroCriptografado, request.Logradouro, protector, value => { item.Endereco.LogradouroCriptografado = protector.Protect(value); alterados.Add("logradouro"); });
        Atualizar(item.Endereco.NumeroCriptografado, request.Numero, protector, value => { item.Endereco.NumeroCriptografado = protector.Protect(value); alterados.Add("numero"); });
        AtualizarOpcional(item.Endereco.ComplementoCriptografado, request.Complemento, protector, value => { item.Endereco.ComplementoCriptografado = OptionalProtect(protector, value); alterados.Add("complemento"); });
        Atualizar(item.Endereco.BairroCriptografado, request.Bairro, protector, value => { item.Endereco.BairroCriptografado = protector.Protect(value); alterados.Add("bairro"); });
        Atualizar(item.Endereco.CidadeCriptografada, request.Cidade, protector, value => { item.Endereco.CidadeCriptografada = protector.Protect(value); alterados.Add("cidade"); });
        Atualizar(item.Endereco.UfCriptografada, request.Uf, protector, value => { item.Endereco.UfCriptografada = protector.Protect(value); alterados.Add("uf"); });
        if (request.ObservacaoInterna is not null) { item.ObservacoesInternasCriptografada = OptionalProtect(protector, request.ObservacaoInterna.Trim()); alterados.Add("observacao_interna"); }
        if (alterados.Count == 0) return Results.NoContent();
        var agora = DateTimeOffset.UtcNow; db.RecadastramentoHistoricos.Add(new RecadastramentoHistorico { Id = Guid.NewGuid(), RecadastramentoId = id, StatusAnterior = item.Status, StatusNovo = item.Status, Tipo = "Edicao", CamposAlterados = string.Join(',', alterados), Observacao = "Dados atualizados no painel administrativo.", AlteradoPor = usuarioId, AlteradoEm = agora });
        await db.SaveChangesAsync(ct); await auditoria.RegistrarAsync(context, "edicao_recadastramento", id.ToString(), ct); return Results.NoContent();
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
        endpoints.MapGet("/api/painel/resumo", ResumoAsync).RequireAuthorization().RequireAuthorization("Diretoria");
        endpoints.MapGet("/api/auditoria", AuditoriaAsync).RequireAuthorization().RequireAuthorization("Administrador");
    }

    private static async Task<IResult> ResumoAsync(SociosDbContext db, IFieldProtector protector, ClaimsPrincipal user, CancellationToken ct)
    {
        var contagens = await db.Recadastramentos.AsNoTracking().GroupBy(x => x.Status).Select(x => new { status = x.Key.ToString(), total = x.Count() }).ToListAsync(ct);
        var desde = DateTimeOffset.UtcNow.AddDays(-29);
        var serie = await db.Recadastramentos.AsNoTracking().Where(x => x.RecebidoEm >= desde).GroupBy(x => x.RecebidoEm.Date).Select(x => new { dia = x.Key, total = x.Count() }).ToListAsync(ct);
        var recentes = await db.Recadastramentos.AsNoTracking().Include(x => x.Titular).OrderByDescending(x => x.RecebidoEm).Take(5).ToListAsync(ct);
        var restrito = user.IsInRole(nameof(PerfilAdmin.Diretoria)) && !user.IsInRole(nameof(PerfilAdmin.Administrador));
        return Results.Ok(new { porStatus = contagens, porDia = serie, recentes = (restrito ? recentes.Take(0) : recentes).Select(x => new { x.Id, x.Protocolo, status = x.Status.ToString(), x.RecebidoEm, nome = protector.Unprotect(x.Titular.NomeCriptografado) }) });
    }

    private static async Task<IResult> AuditoriaAsync(string? acao, string? usuarioId, DateTimeOffset? de, DateTimeOffset? ate, int pagina, int tamanho, AuditoriaDbContext db, AdminDbContext admin, CancellationToken ct)
    {
        var query = db.Eventos.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(acao)) query = query.Where(x => x.Acao == acao);
        if (!string.IsNullOrWhiteSpace(usuarioId)) query = query.Where(x => x.UsuarioId == usuarioId);
        if (de is not null) query = query.Where(x => x.Quando >= de);
        if (ate is not null) query = query.Where(x => x.Quando < ate.Value.AddDays(1));
        pagina = Math.Max(1, pagina); tamanho = Math.Clamp(tamanho == 0 ? 25 : tamanho, 1, 100);
        var total = await query.CountAsync(ct);
        var eventos = await query.OrderByDescending(x => x.Quando).Skip((pagina - 1) * tamanho).Take(tamanho).ToListAsync(ct);
        var ids = eventos.Select(x => x.UsuarioId).Where(x => x is not null).Distinct().ToArray();
        var nomes = await admin.Usuarios.AsNoTracking().Where(x => ids.Contains(x.Id.ToString())).ToDictionaryAsync(x => x.Id.ToString(), x => x.Nome, ct);
        return Results.Ok(new { pagina, tamanho, total, itens = eventos.Select(x => new { x.Id, x.Quando, x.Acao, x.RegistroId, usuario = x.UsuarioId is not null && nomes.TryGetValue(x.UsuarioId, out var nome) ? nome : "Sistema", x.Ip }) });
    }

    private static void Atualizar(string atualProtegido, string? novo, IFieldProtector protector, Action<string> aplicar)
    {
        if (novo is null) return;
        var valor = novo.Trim(); if (!string.Equals(protector.Unprotect(atualProtegido), valor, StringComparison.Ordinal)) aplicar(valor);
    }

    private static void AtualizarOpcional(string? atualProtegido, string? novo, IFieldProtector protector, Action<string> aplicar)
    {
        if (novo is null) return;
        var valor = novo.Trim(); var atual = Optional(protector, atualProtegido) ?? string.Empty; if (!string.Equals(atual, valor, StringComparison.Ordinal)) aplicar(valor);
    }

    private static string? OptionalProtect(IFieldProtector protector, string value) => string.IsNullOrWhiteSpace(value) ? null : protector.Protect(value);
    private static string? OptionalIndex(IFieldProtector protector, string value) => string.IsNullOrWhiteSpace(value) ? null : protector.BlindIndex(value);
    private static List<string> CamposObrigatoriosAusentes(Recadastramento item, IFieldProtector protector)
    {
        var ausentes = new List<string>();
        if (string.IsNullOrWhiteSpace(Optional(protector, item.Titular.CpfCriptografado))) ausentes.Add("CPF");
        if (string.IsNullOrWhiteSpace(Optional(protector, item.Titular.EmailCriptografado))) ausentes.Add("e-mail");
        if (string.IsNullOrWhiteSpace(protector.Unprotect(item.Titular.TelefoneCriptografado))) ausentes.Add("telefone");
        if (string.IsNullOrWhiteSpace(Optional(protector, item.Titular.NumeroTituloCriptografado))) ausentes.Add("número do título");
        if (string.IsNullOrWhiteSpace(protector.Unprotect(item.Endereco.CepCriptografado))) ausentes.Add("CEP");
        if (string.IsNullOrWhiteSpace(protector.Unprotect(item.Endereco.LogradouroCriptografado))) ausentes.Add("logradouro");
        if (string.IsNullOrWhiteSpace(protector.Unprotect(item.Endereco.NumeroCriptografado))) ausentes.Add("número");
        if (string.IsNullOrWhiteSpace(protector.Unprotect(item.Endereco.BairroCriptografado))) ausentes.Add("bairro");
        if (string.IsNullOrWhiteSpace(protector.Unprotect(item.Endereco.CidadeCriptografada))) ausentes.Add("cidade");
        if (string.IsNullOrWhiteSpace(protector.Unprotect(item.Endereco.UfCriptografada))) ausentes.Add("UF");
        return ausentes;
    }

    private static string Normalizar(string value) => string.Join(' ', value.Trim().ToUpperInvariant().Normalize(System.Text.NormalizationForm.FormD).Where(c => CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)).Normalize(System.Text.NormalizationForm.FormC);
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
