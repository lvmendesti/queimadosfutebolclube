using Microsoft.EntityFrameworkCore;

namespace Qfc.Auditoria;

public sealed class AuditoriaDbContext(DbContextOptions<AuditoriaDbContext> options) : DbContext(options)
{
    public DbSet<AuditoriaEvento> Eventos => Set<AuditoriaEvento>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AuditoriaEvento>(entity =>
        {
            entity.ToTable("eventos");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).HasColumnName("id");
            entity.Property(x => x.Quando).HasColumnName("quando");
            entity.Property(x => x.Acao).HasColumnName("acao").HasMaxLength(80).IsRequired();
            entity.Property(x => x.RegistroId).HasColumnName("registro_id").HasMaxLength(80);
            entity.Property(x => x.UsuarioId).HasColumnName("usuario_id").HasMaxLength(80);
            entity.Property(x => x.Ip).HasColumnName("ip").HasMaxLength(64);
        });
    }
}

public sealed class AuditoriaEvento
{
    public Guid Id { get; set; }
    public DateTimeOffset Quando { get; set; }
    public string Acao { get; set; } = string.Empty;
    public string? RegistroId { get; set; }
    public string? UsuarioId { get; set; }
    public string? Ip { get; set; }
}
