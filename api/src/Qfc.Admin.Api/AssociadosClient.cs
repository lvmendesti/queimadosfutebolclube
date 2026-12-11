using System.Net;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text.Json;

namespace Qfc.Admin.Api;

public sealed record AssociadoPayload(Guid OrigemRecadastramentoId, string Nome, string? Cpf, string DataNascimento, string? Email, string Telefone, object Endereco, Guid TipoTituloId, string NumeroTitulo, object[] Dependentes, string Protocolo);
public sealed record DependentePayload(string Nome, string DataNascimento, string Parentesco);
public sealed record AssociadoCriadoResponse(Guid AssociadoId);
public sealed record TipoTituloResponse(Guid Id, string Codigo, string Nome);
public sealed class AssociadosApiException(HttpStatusCode status, string codigo, string mensagem) : Exception(mensagem) { public HttpStatusCode Status { get; } = status; public string Codigo { get; } = codigo; }

public sealed class AssociadosClient(HttpClient http, IConfiguration config)
{
    public async Task<IReadOnlyList<TipoTituloResponse>> ListarTiposAsync(ClaimsPrincipal actor, CancellationToken ct)
    {
        var token = await ObterTokenAsync(actor, ct); using var request = new HttpRequestMessage(HttpMethod.Get, "/tipos-titulo"); request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token); var response = await http.SendAsync(request, ct); if (!response.IsSuccessStatusCode) throw Indisponivel(); return await response.Content.ReadFromJsonAsync<IReadOnlyList<TipoTituloResponse>>(cancellationToken: ct) ?? [];
    }
    public async Task<bool> VerificarIdempotenciaAsync(string chave, ClaimsPrincipal actor, CancellationToken ct)
    {
        var token = await ObterTokenAsync(actor, ct); using var request = new HttpRequestMessage(HttpMethod.Get, $"/internal/idempotencias/{Uri.EscapeDataString(chave)}"); request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token); var response = await http.SendAsync(request, ct); if (response.StatusCode == HttpStatusCode.NotFound) return false; if (!response.IsSuccessStatusCode) throw Indisponivel(); return true;
    }
    public async Task<AssociadoCriadoResponse> CriarAsync(AssociadoPayload payload, string chave, ClaimsPrincipal actor, CancellationToken ct)
    {
        var accessToken = await ObterTokenAsync(actor, ct); using var request = new HttpRequestMessage(HttpMethod.Post, "/associados") { Content = JsonContent.Create(payload) }; request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", accessToken); request.Headers.Add("Idempotency-Key", chave); HttpResponseMessage response;
        try { response = await http.SendAsync(request, ct); } catch (TaskCanceledException) when (!ct.IsCancellationRequested) { throw new AssociadosApiException(HttpStatusCode.GatewayTimeout, "ASSOCIADOS_TIMEOUT", "A API de associados não respondeu a tempo."); } catch (HttpRequestException) { throw Indisponivel(); }
        var body = await response.Content.ReadFromJsonAsync<JsonElement>(cancellationToken: ct); if (!response.IsSuccessStatusCode) { var codigo = body.ValueKind == JsonValueKind.Object && body.TryGetProperty("codigo", out var c) ? c.GetString() ?? "ERRO_ASSOCIADOS" : "ERRO_ASSOCIADOS"; var mensagem = body.ValueKind == JsonValueKind.Object && body.TryGetProperty("mensagem", out var m) ? m.GetString() ?? "Não foi possível criar o associado." : "Não foi possível criar o associado."; throw new AssociadosApiException(response.StatusCode, codigo, mensagem); } return new AssociadoCriadoResponse(body.GetProperty("associadoId").GetGuid());
    }
    private async Task<string> ObterTokenAsync(ClaimsPrincipal actor, CancellationToken ct)
    {
        HttpResponseMessage response; try { response = await http.PostAsJsonAsync("/internal/auth/token", new { clientId = config["QFC_SERVICE_CLIENT_ID"], clientSecret = config["QFC_SERVICE_CLIENT_SECRET"], actorId = actor.FindFirstValue(ClaimTypes.NameIdentifier), actorPerfil = actor.FindFirstValue(ClaimTypes.Role) }, ct); } catch (TaskCanceledException) when (!ct.IsCancellationRequested) { throw new AssociadosApiException(HttpStatusCode.GatewayTimeout, "ASSOCIADOS_TIMEOUT", "A API de associados não respondeu a tempo."); } catch (HttpRequestException) { throw Indisponivel(); } if (!response.IsSuccessStatusCode) throw Indisponivel(); var token = await response.Content.ReadFromJsonAsync<ServiceTokenResponse>(cancellationToken: ct) ?? throw Indisponivel(); return token.AccessToken;
    }
    private static AssociadosApiException Indisponivel() => new(HttpStatusCode.ServiceUnavailable, "ASSOCIADOS_INDISPONIVEL", "A API de associados está indisponível.");
    private sealed record ServiceTokenResponse(string AccessToken, string TokenType, int ExpiresIn);
}
