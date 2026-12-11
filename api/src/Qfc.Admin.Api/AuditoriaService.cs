using System.Security.Claims;
using Qfc.Auditoria;

namespace Qfc.Admin.Api;

public sealed class AuditoriaService(AuditoriaDbContext db)
{
    public async Task RegistrarAsync(HttpContext context, string acao, string? registroId = null, CancellationToken cancellationToken = default)
    {
        var ip = context.Connection.RemoteIpAddress?.ToString();
        db.Eventos.Add(new AuditoriaEvento
        {
            Id = Guid.NewGuid(),
            Quando = DateTimeOffset.UtcNow,
            Acao = acao,
            RegistroId = registroId,
            UsuarioId = context.User.FindFirstValue(ClaimTypes.NameIdentifier),
            Ip = ip
        });
        await db.SaveChangesAsync(cancellationToken);
    }
}
