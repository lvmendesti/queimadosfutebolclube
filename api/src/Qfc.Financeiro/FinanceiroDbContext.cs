using Microsoft.EntityFrameworkCore;

namespace Qfc.Financeiro;

public sealed class FinanceiroDbContext(DbContextOptions<FinanceiroDbContext> options) : DbContext(options);
