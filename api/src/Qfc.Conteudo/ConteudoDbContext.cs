using Microsoft.EntityFrameworkCore;

namespace Qfc.Conteudo;

public sealed class ConteudoDbContext(DbContextOptions<ConteudoDbContext> options) : DbContext(options);
