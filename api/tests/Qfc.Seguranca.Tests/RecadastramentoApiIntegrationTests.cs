using System.Net;
using System.Net.Http.Json;
using System.Text.RegularExpressions;

namespace Qfc.Seguranca.Tests;

public sealed class RecadastramentoApiIntegrationTests
{
    [Fact]
    public async Task PostValidoRetorna201ComProtocolo()
    {
        var baseUrl = Environment.GetEnvironmentVariable("QFC_SOCIO_API_TEST_URL");
        if (string.IsNullOrWhiteSpace(baseUrl))
        {
            return;
        }

        using var client = new HttpClient { BaseAddress = new Uri(baseUrl!) };
        using var request = new HttpRequestMessage(HttpMethod.Post, "/v1/recadastramentos");
        request.Headers.Add("Idempotency-Key", Guid.NewGuid().ToString());
        request.Content = JsonContent.Create(new
        {
            site = "",
            titular = new
            {
                nome = "Teste Integracao QFC",
                dataNascimento = "1985-03-15",
                cpf = "",
                titulo = new { numero = "9988", naoSeiNumero = false, categoria = "Contribuinte" },
                telefone = "21999997777",
                whatsapp = false,
                email = "",
                endereco = new { cep = "26310000", logradouro = "Rua de Teste", numero = "1", complemento = "", bairro = "Centro", cidade = "Queimados", uf = "RJ" }
            },
            dependentes = Array.Empty<object>(),
            consentimentoLGPD = true
        });

        using var response = await client.SendAsync(request);
        var body = await response.Content.ReadFromJsonAsync<ProtocoloResponse>();

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(body);
        Assert.Matches(new Regex(@"^QFC-\d{4}-\d{6}$"), body!.Protocolo);
    }

    private sealed record ProtocoloResponse(string Protocolo);
}
