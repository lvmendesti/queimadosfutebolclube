using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Qfc.Associados;
using Qfc.Compartilhado;

public sealed class AssociadoBusinessException(string codigo, string mensagem, int statusCode) : Exception(mensagem) { public string Codigo { get; } = codigo; public int StatusCode { get; } = statusCode; }
public sealed record CriacaoAssociadoResult(Guid AssociadoId, bool Novo);
public sealed class AssociadoService(AssociadosDbContext db, IFieldProtector protector)
{
    public async Task<CriacaoAssociadoResult> CriarOuRenovarAsync(AssociadoRequest request, string chave, string? responsavel, CancellationToken ct)
    {
        var hash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(JsonSerializer.Serialize(request))));
        var existenteChave = await db.Idempotencias.AsNoTracking().SingleOrDefaultAsync(x => x.Chave == chave, ct);
        if (existenteChave is not null) { if (existenteChave.RequestHash != hash) throw new AssociadoBusinessException("IDEMPOTENCY_CONFLITO", "A chave de idempotência já foi usada com outro pedido.", 409); return new(existenteChave.AssociadoId, false); }
        if (request.TipoTituloId == Guid.Empty || string.IsNullOrWhiteSpace(request.NumeroTitulo)) throw new AssociadoBusinessException("TITULO_INVALIDO", "Tipo e número do título são obrigatórios.", 422);
        var tipo = await db.TiposTitulo.SingleOrDefaultAsync(x => x.Id == request.TipoTituloId && x.Ativo, ct) ?? throw new AssociadoBusinessException("TIPO_TITULO_INVALIDO", "O tipo de título não está ativo.", 422);
        var cpf = Digitos(request.Cpf); if (cpf.Length != 11 || !CpfValido(cpf)) throw new AssociadoBusinessException("CPF_INVALIDO", "O CPF informado é inválido.", 422);
        await using var tx = await db.Database.BeginTransactionAsync(ct);
        var cpfHmac = protector.BlindIndex(cpf); var associado = await db.Associados.Include(x => x.Dependentes).SingleOrDefaultAsync(x => x.CpfHmac == cpfHmac, ct);
        if (associado is not null && (associado.TipoTituloId != tipo.Id || associado.NumeroTitulo != request.NumeroTitulo.Trim())) throw new AssociadoBusinessException("CPF_COM_TITULO_DIFERENTE", "O CPF já está associado a outro título.", 409);
        var now = DateTimeOffset.UtcNow;
        if (associado is null) { associado = new Associado { Id = Guid.NewGuid(), TipoTituloId = tipo.Id, NumeroTitulo = request.NumeroTitulo.Trim(), CriadoEm = now, Ativo = true }; db.Associados.Add(associado); }
        associado.NomeCriptografado = protector.Protect(request.Nome.Trim()); associado.NomeHmac = protector.BlindIndex(request.Nome); associado.CpfCriptografado = protector.Protect(cpf); associado.CpfHmac = cpfHmac; associado.DataNascimentoCriptografada = protector.Protect(request.DataNascimento); associado.EmailCriptografado = ProtectOptional(request.Email); associado.EmailHmac = IndexOptional(request.Email); associado.TelefoneCriptografado = protector.Protect(request.Telefone); associado.TelefoneHmac = protector.BlindIndex(request.Telefone); associado.EnderecoCriptografado = protector.Protect(JsonSerializer.Serialize(request.Endereco)); associado.AtualizadoEm = now;
        foreach (var antigo in associado.Dependentes.Where(x => x.Ativo)) antigo.Ativo = false;
        foreach (var dependente in request.Dependentes) db.AssociadoDependentes.Add(new AssociadoDependente { Id = Guid.NewGuid(), Associado = associado, NomeCriptografado = protector.Protect(dependente.Nome), DataNascimentoCriptografada = protector.Protect(dependente.DataNascimento), Parentesco = dependente.Parentesco.Trim(), CriadoEm = now, Ativo = true });
        db.AssociadoRecadastramentos.Add(new AssociadoRecadastramento { Id = Guid.NewGuid(), Associado = associado, RecadastramentoId = request.OrigemRecadastramentoId, AprovadoEm = now, ResponsavelUsuarioId = Guid.TryParse(responsavel, out var actor) ? actor : Guid.Empty });
        db.Idempotencias.Add(new IdempotenciaAssociado { Chave = chave, RequestHash = hash, Associado = associado, CriadoEm = now });
        if (!string.IsNullOrWhiteSpace(request.Email)) db.Emails.Add(EmailOutboxFactory.Criar(associado, request.Email!, protector, tipo.Nome, request.Protocolo, request.NumeroTitulo, now));
        await db.SaveChangesAsync(ct); await tx.CommitAsync(ct); return new(associado.Id, true);
    }
    private string? ProtectOptional(string? value) => string.IsNullOrWhiteSpace(value) ? null : protector.Protect(value.Trim());
    private string? IndexOptional(string? value) => string.IsNullOrWhiteSpace(value) ? null : protector.BlindIndex(value);
    private static string Digitos(string? value) => new((value ?? "").Where(char.IsDigit).ToArray());
    private static bool CpfValido(string cpf) { if (cpf.Distinct().Count() == 1) return false; for (var i = 9; i <= 10; i++) { var sum = 0; for (var j = 0; j < i; j++) sum += (cpf[j] - '0') * (i + 1 - j); var check = (sum * 10) % 11 % 10; if (check != cpf[i] - '0') return false; } return true; }
}
public static class EmailOutboxFactory
{
    public static EmailOutbox Criar(Associado associado, string email, IFieldProtector protector, string tipo = "Associação", string protocolo = "", string numeroTitulo = "", DateTimeOffset aprovadoEm = default) { var nome = protector.Unprotect(associado.NomeCriptografado); if (aprovadoEm == default) aprovadoEm = DateTimeOffset.UtcNow; var assunto = "Associação confirmada - Queimados FC"; var texto = $"Olá, {nome}!\n\nSua associação ao Queimados FC foi confirmada.\nTipo de título: {tipo}\nNúmero do título: {numeroTitulo}\nProtocolo: {protocolo}\nData da aprovação: {aprovadoEm:dd/MM/yyyy}\n\nContato: queimadosfutebolclube.com.br"; var html = $"<div style='font-family:Arial,sans-serif;color:#111;max-width:600px;margin:auto'><header style='background:#050505;color:#d4af37;padding:24px;text-align:center'><strong>QUEIMADOS FC</strong></header><main style='padding:24px'><h1>Associação confirmada</h1><p>Olá, {System.Net.WebUtility.HtmlEncode(nome)}!</p><p>Sua associação foi confirmada.</p><dl><dt>Tipo de título</dt><dd>{System.Net.WebUtility.HtmlEncode(tipo)}</dd><dt>Número do título</dt><dd>{System.Net.WebUtility.HtmlEncode(numeroTitulo)}</dd><dt>Protocolo</dt><dd>{System.Net.WebUtility.HtmlEncode(protocolo)}</dd><dt>Data da aprovação</dt><dd>{aprovadoEm:dd/MM/yyyy}</dd></dl><p>Contato: queimadosfutebolclube.com.br</p></main></div>"; return new() { Id = Guid.NewGuid(), Associado = associado, AssociadoId = associado.Id, Tipo = "ConfirmacaoAssociacao", DestinatarioCriptografado = protector.Protect(email), Assunto = assunto, ConteudoHtmlCriptografado = protector.Protect(html), ConteudoTextoCriptografado = protector.Protect(texto), Status = "Pendente", AgendadoEm = DateTimeOffset.UtcNow, CriadoEm = DateTimeOffset.UtcNow }; }
}
