using Qfc.Socios;

namespace Qfc.Socio.Api;

public static class RecadastramentoEndpoints
{
    public static RouteGroupBuilder MapRecadastramentoEndpoints(this IEndpointRouteBuilder endpoints, string privacyPolicyVersion)
    {
        var group = endpoints.MapGroup("/v1/recadastramentos")
            .RequireCors("recadastramento")
            .RequireRateLimiting("recadastramento");

        group.MapPost("", (HttpContext httpContext, RecadastramentoRequest request, RecadastramentoService service, CancellationToken cancellationToken) =>
            CriarAsync(httpContext, request, service, privacyPolicyVersion, cancellationToken))
            .Produces<RecadastramentoResponse>(StatusCodes.Status201Created)
            .ProducesValidationProblem(400)
            .ProducesValidationProblem(422)
            .Produces(429);

        return group;
    }

    private static async Task<IResult> CriarAsync(
        HttpContext httpContext,
        RecadastramentoRequest request,
        RecadastramentoService service,
        string privacyPolicyVersion,
        CancellationToken cancellationToken)
    {
        if (!string.IsNullOrWhiteSpace(request.Site)) return Results.Accepted();

        var erros = Validar(request);
        if (erros.Count > 0) return Results.ValidationProblem(erros, statusCode: 422);

        var idempotencyKey = httpContext.Request.Headers["Idempotency-Key"].ToString();
        if (string.IsNullOrWhiteSpace(idempotencyKey) || idempotencyKey.Length > 128)
        {
            return Results.ValidationProblem(new Dictionary<string, string[]>
            {
                ["Idempotency-Key"] = ["Envie uma chave de idempotência válida."]
            }, statusCode: 422);
        }

        var titular = request.Titular!;
        var command = new CriarRecadastramentoCommand(
            titular.Nome.Trim(), titular.DataNascimento, LimparOpcional(titular.Cpf), LimparOpcional(titular.Email),
            titular.Titulo!.Numero.Trim(), titular.Titulo.Categoria.Trim(), SomenteDigitos(titular.Telefone), titular.Whatsapp,
            SomenteDigitos(titular.Endereco!.Cep), titular.Endereco.Logradouro.Trim(), titular.Endereco.Numero.Trim(), LimparOpcional(titular.Endereco.Complemento),
            titular.Endereco.Bairro.Trim(), titular.Endereco.Cidade.Trim(), titular.Endereco.Uf.Trim().ToUpperInvariant(),
            (request.Dependentes ?? []).Select(x => new DependenteCommand(x.Nome.Trim(), x.Parentesco.Trim(), x.DataNascimento)).ToArray(),
            privacyPolicyVersion, idempotencyKey);

        var criado = await service.CriarAsync(command, cancellationToken);
        return Results.Created($"/v1/recadastramentos/{criado.Protocolo}", new RecadastramentoResponse(
            criado.Protocolo,
            string.IsNullOrWhiteSpace(titular.Email) ? null : "Pendente"));
    }

    private static Dictionary<string, string[]> Validar(RecadastramentoRequest request)
    {
        var erros = new Dictionary<string, string[]>();
        var titular = request.Titular;
        if (titular is null)
        {
            erros["titular"] = ["Os dados do titular são obrigatórios."];
            return erros;
        }

        if (!request.ConsentimentoLGPD) erros["consentimentoLGPD"] = ["O consentimento é obrigatório."];
        if (titular.Nome.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries).Length < 2 || titular.Nome.Length > 120) erros["nome"] = ["Informe o nome completo."];
        if (titular.DataNascimento > DateOnly.FromDateTime(DateTime.UtcNow).AddYears(-18)) erros["dataNascimento"] = ["O recadastramento de menores exige o fluxo do responsável legal."];
        if (!string.IsNullOrWhiteSpace(titular.Cpf) && !CpfValido(titular.Cpf)) erros["cpf"] = ["CPF inválido."];
        if (!string.IsNullOrWhiteSpace(titular.Email) && (titular.Email.Length > 120 || !titular.Email.Contains('@'))) erros["email"] = ["E-mail inválido."];
        if (SomenteDigitos(titular.Telefone).Length is < 10 or > 11) erros["telefone"] = ["Informe um telefone com DDD."];
        if (titular.Titulo is null || (!titular.Titulo.NaoSeiNumero && string.IsNullOrWhiteSpace(titular.Titulo.Numero))) erros["tituloNumero"] = ["Informe o número do título."];
        if (titular.Titulo is null || string.IsNullOrWhiteSpace(titular.Titulo.Categoria) || titular.Titulo.Categoria.Length > 32) erros["categoria"] = ["Informe a categoria do título."];

        var endereco = titular.Endereco;
        if (endereco is null || SomenteDigitos(endereco.Cep).Length != 8 || string.IsNullOrWhiteSpace(endereco.Logradouro) || string.IsNullOrWhiteSpace(endereco.Numero) || string.IsNullOrWhiteSpace(endereco.Bairro) || string.IsNullOrWhiteSpace(endereco.Cidade) || endereco.Uf.Trim().Length != 2) erros["endereco"] = ["Informe o endereço completo."];

        var dependentes = request.Dependentes ?? [];
        if (dependentes.Count > 6) erros["dependentes"] = ["É permitido informar até 6 dependentes."];
        else if (dependentes.Any(x => x.DataNascimento > DateOnly.FromDateTime(DateTime.UtcNow).AddYears(-18))) erros["dependentes"] = ["Dependentes menores exigem o fluxo do responsável legal."];
        return erros;
    }

    private static string SomenteDigitos(string valor) => new(valor.Where(char.IsDigit).ToArray());
    private static string? LimparOpcional(string? valor) => string.IsNullOrWhiteSpace(valor) ? null : valor.Trim();

    private static bool CpfValido(string valor)
    {
        var cpf = SomenteDigitos(valor);
        if (cpf.Length != 11 || cpf.All(x => x == cpf[0])) return false;
        var calcular = (int tamanho) =>
        {
            var soma = Enumerable.Range(0, tamanho).Sum(i => (cpf[i] - '0') * (tamanho + 1 - i));
            var resto = (soma * 10) % 11;
            return resto == 10 ? 0 : resto;
        };
        return calcular(9) == cpf[9] - '0' && calcular(10) == cpf[10] - '0';
    }
}

public sealed record RecadastramentoRequest(string? Site, TitularRequest? Titular, IReadOnlyCollection<DependenteRequest>? Dependentes, bool ConsentimentoLGPD);
public sealed record TitularRequest(string Nome, DateOnly DataNascimento, string? Cpf, TituloRequest? Titulo, string Telefone, bool Whatsapp, string? Email, EnderecoRequest? Endereco);
public sealed record TituloRequest(string Numero, bool NaoSeiNumero, string Categoria);
public sealed record EnderecoRequest(string Cep, string Logradouro, string Numero, string? Complemento, string Bairro, string Cidade, string Uf);
public sealed record DependenteRequest(string Nome, string Parentesco, DateOnly DataNascimento);
public sealed record RecadastramentoResponse(string Protocolo, string? EmailStatus);
