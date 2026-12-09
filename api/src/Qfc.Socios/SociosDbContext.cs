using Microsoft.EntityFrameworkCore;

namespace Qfc.Socios;

public sealed class SociosDbContext(DbContextOptions<SociosDbContext> options) : DbContext(options);
