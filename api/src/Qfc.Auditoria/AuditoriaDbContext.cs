using Microsoft.EntityFrameworkCore;

namespace Qfc.Auditoria;

public sealed class AuditoriaDbContext(DbContextOptions<AuditoriaDbContext> options) : DbContext(options);
