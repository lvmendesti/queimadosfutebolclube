using System.Security.Claims;

namespace Qfc.Admin.Api;

public static class TipoTituloEndpoints
{
    public static void MapTipoTituloEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/api/tipos-titulo", async (AssociadosClient client, ClaimsPrincipal user, CancellationToken ct) => Results.Ok(await client.ListarTiposAsync(user, ct))).RequireAuthorization("Secretaria");
    }
}
