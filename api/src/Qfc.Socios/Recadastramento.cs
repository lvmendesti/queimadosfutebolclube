using Microsoft.EntityFrameworkCore;
using Qfc.Compartilhado;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;

namespace Qfc.Socios;

public enum StatusRecadastramento
{
    Recebido = 1,
    EmAnalise = 2,
    SolicitarCorrecao = 3,
    Pendente = SolicitarCorrecao,
    Aprovado = 4,
    Rejeitado = 5,
    ConvertidoEmSocio = 6,
    Cancelado = 7
}

public sealed class Recadastramento
{
    public Guid Id { get; set; }
    public string Protocolo { get; set; } = string.Empty;
    public StatusRecadastramento Status { get; set; }
    public DateTimeOffset RecebidoEm { get; set; }
    public string PoliticaPrivacidadeVersao { get; set; } = string.Empty;
    public DateTimeOffset ConsentimentoEm { get; set; }
    public DateTimeOffset? StatusAlteradoEm { get; set; }
    public string? StatusObservacao { get; set; }
    public string? ObservacoesInternasCriptografada { get; set; }
    public Guid? AssociadoId { get; set; }
    public Guid? AprovacaoTipoTituloId { get; set; }
    public string? AprovacaoNumeroTituloCriptografado { get; set; }
    public bool? AprovacaoEmAndamento { get; set; }
    public string? AprovacaoChave { get; set; }
    public string? AprovacaoPayloadCriptografado { get; set; }
    public string? UltimaFalhaAprovacao { get; set; }
    public DateTimeOffset? UltimaFalhaAprovacaoEm { get; set; }
    public string IdempotencyKeyHash { get; set; } = string.Empty;
    public RecadastramentoTitular Titular { get; set; } = new();
    public RecadastramentoEndereco Endereco { get; set; } = new();
    public List<RecadastramentoDependente> Dependentes { get; set; } = [];
    public List<RecadastramentoHistorico> Historico { get; set; } = [];
}

public sealed class RecadastramentoTitular
{
    public Guid RecadastramentoId { get; set; }
    public string NomeCriptografado { get; set; } = string.Empty;
    public string NomeIndice { get; set; } = string.Empty;
    public string DataNascimentoCriptografada { get; set; } = string.Empty;
    public string? CpfCriptografado { get; set; }
    public string? CpfIndice { get; set; }
    public string? EmailCriptografado { get; set; }
    public string? EmailIndice { get; set; }
    public string TelefoneCriptografado { get; set; } = string.Empty;
    public string TelefoneIndice { get; set; } = string.Empty;
    public string? NumeroTituloCriptografado { get; set; }
    public string CategoriaTitulo { get; set; } = string.Empty;
    public bool Whatsapp { get; set; }
    public Recadastramento Recadastramento { get; set; } = null!;
}

public sealed class RecadastramentoEndereco
{
    public Guid RecadastramentoId { get; set; }
    public string CepCriptografado { get; set; } = string.Empty;
    public string LogradouroCriptografado { get; set; } = string.Empty;
    public string NumeroCriptografado { get; set; } = string.Empty;
    public string? ComplementoCriptografado { get; set; }
    public string BairroCriptografado { get; set; } = string.Empty;
    public string CidadeCriptografada { get; set; } = string.Empty;
    public string UfCriptografada { get; set; } = string.Empty;
    public Recadastramento Recadastramento { get; set; } = null!;
}

public sealed class RecadastramentoDependente
{
    public Guid Id { get; set; }
    public Guid RecadastramentoId { get; set; }
    public string NomeCriptografado { get; set; } = string.Empty;
    public string Parentesco { get; set; } = string.Empty;
    public string DataNascimentoCriptografada { get; set; } = string.Empty;
    public Recadastramento Recadastramento { get; set; } = null!;
}

public sealed class RecadastramentoHistorico
{
    public Guid Id { get; set; }
    public Guid RecadastramentoId { get; set; }
    public StatusRecadastramento? StatusAnterior { get; set; }
    public StatusRecadastramento StatusNovo { get; set; }
    public string? Observacao { get; set; }
    public string Tipo { get; set; } = "Status";
    public string? CamposAlterados { get; set; }
    public string? AlteradoPor { get; set; }
    public DateTimeOffset AlteradoEm { get; set; }
    public Recadastramento Recadastramento { get; set; } = null!;
}

public sealed record CriarRecadastramentoCommand(string Nome, DateOnly DataNascimento, string? Cpf, string? Email, string NumeroTitulo, string CategoriaTitulo, string Telefone, bool Whatsapp, string Cep, string Logradouro, string Numero, string? Complemento, string Bairro, string Cidade, string Uf, IReadOnlyCollection<DependenteCommand> Dependentes, string PoliticaPrivacidadeVersao, string IdempotencyKey);
public sealed record DependenteCommand(string Nome, string Parentesco, DateOnly DataNascimento);
public sealed record RecadastramentoCriado(string Protocolo, bool JaExistia);

public sealed class RecadastramentoService(SociosDbContext db, IFieldProtector protector)
{
    public async Task<RecadastramentoCriado> CriarAsync(CriarRecadastramentoCommand command, CancellationToken cancellationToken)
    {
        var idempotencyHash = protector.BlindIndex(command.IdempotencyKey);
        var existente = await db.Recadastramentos.AsNoTracking().SingleOrDefaultAsync(x => x.IdempotencyKeyHash == idempotencyHash, cancellationToken);
        if (existente is not null) return new RecadastramentoCriado(existente.Protocolo, true);

        var agora = DateTimeOffset.UtcNow;
        var item = new Recadastramento
        {
            Id = Guid.NewGuid(),
            Protocolo = $"QFC-{agora:yyyy}-{Convert.ToHexString(RandomNumberGenerator.GetBytes(4))}",
            Status = StatusRecadastramento.Recebido,
            RecebidoEm = agora,
            PoliticaPrivacidadeVersao = command.PoliticaPrivacidadeVersao,
            ConsentimentoEm = agora,
            IdempotencyKeyHash = idempotencyHash,
            Titular = new RecadastramentoTitular
            {
                NomeCriptografado = protector.Protect(command.Nome), NomeIndice = protector.BlindIndex(Normalizar(command.Nome)),
                DataNascimentoCriptografada = protector.Protect(command.DataNascimento.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)),
                CpfCriptografado = ProtectOptional(command.Cpf), CpfIndice = IndexOptional(command.Cpf),
                EmailCriptografado = ProtectOptional(command.Email), EmailIndice = IndexOptional(command.Email),
                TelefoneCriptografado = protector.Protect(command.Telefone), TelefoneIndice = protector.BlindIndex(command.Telefone),
                NumeroTituloCriptografado = ProtectOptional(command.NumeroTitulo), CategoriaTitulo = command.CategoriaTitulo, Whatsapp = command.Whatsapp
            },
            Endereco = new RecadastramentoEndereco
            {
                CepCriptografado = protector.Protect(command.Cep), LogradouroCriptografado = protector.Protect(command.Logradouro), NumeroCriptografado = protector.Protect(command.Numero),
                ComplementoCriptografado = ProtectOptional(command.Complemento), BairroCriptografado = protector.Protect(command.Bairro), CidadeCriptografada = protector.Protect(command.Cidade), UfCriptografada = protector.Protect(command.Uf)
            },
            Dependentes = command.Dependentes.Select(x => new RecadastramentoDependente { Id = Guid.NewGuid(), NomeCriptografado = protector.Protect(x.Nome), Parentesco = x.Parentesco, DataNascimentoCriptografada = protector.Protect(x.DataNascimento.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)) }).ToList()
        };
        item.Historico.Add(new RecadastramentoHistorico { Id = Guid.NewGuid(), RecadastramentoId = item.Id, StatusNovo = item.Status, Tipo = "Criacao", AlteradoPor = "sistema", AlteradoEm = agora, Observacao = "Recadastramento recebido pelo formulário público." });
        db.Recadastramentos.Add(item);
        await db.SaveChangesAsync(cancellationToken);
        return new RecadastramentoCriado(item.Protocolo, false);
    }

    private string? ProtectOptional(string? value) => string.IsNullOrWhiteSpace(value) ? null : protector.Protect(value);
    private string? IndexOptional(string? value) => string.IsNullOrWhiteSpace(value) ? null : protector.BlindIndex(value);
    private static string Normalizar(string value) => string.Join(' ', value.Trim().ToUpperInvariant().Normalize(NormalizationForm.FormD).Where(c => CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)).Normalize(NormalizationForm.FormC);
}
