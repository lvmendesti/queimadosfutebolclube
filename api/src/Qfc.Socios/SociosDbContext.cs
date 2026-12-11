using Microsoft.EntityFrameworkCore;

namespace Qfc.Socios;

public sealed class SociosDbContext(DbContextOptions<SociosDbContext> options) : DbContext(options)
{
    public DbSet<Recadastramento> Recadastramentos => Set<Recadastramento>();
    public DbSet<RecadastramentoTitular> RecadastramentoTitulares => Set<RecadastramentoTitular>();
    public DbSet<RecadastramentoEndereco> RecadastramentoEnderecos => Set<RecadastramentoEndereco>();
    public DbSet<RecadastramentoDependente> RecadastramentoDependentes => Set<RecadastramentoDependente>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Recadastramento>(entity =>
        {
            entity.ToTable("recadastramentos");
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => x.Protocolo).IsUnique();
            entity.HasIndex(x => x.IdempotencyKeyHash).IsUnique();
            entity.Property(x => x.Protocolo).HasMaxLength(32).IsRequired();
            entity.Property(x => x.PoliticaPrivacidadeVersao).HasMaxLength(32).IsRequired();
            entity.Property(x => x.StatusObservacao).HasMaxLength(1000);
            entity.HasOne(x => x.Titular).WithOne(x => x.Recadastramento).HasForeignKey<RecadastramentoTitular>(x => x.RecadastramentoId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(x => x.Endereco).WithOne(x => x.Recadastramento).HasForeignKey<RecadastramentoEndereco>(x => x.RecadastramentoId).OnDelete(DeleteBehavior.Cascade);
            entity.HasMany(x => x.Dependentes).WithOne(x => x.Recadastramento).HasForeignKey(x => x.RecadastramentoId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<RecadastramentoTitular>(entity =>
        {
            entity.ToTable("recadastramento_titulares");
            entity.HasKey(x => x.RecadastramentoId);
            entity.Property(x => x.NomeCriptografado).HasMaxLength(512).IsRequired();
            entity.Property(x => x.DataNascimentoCriptografada).HasMaxLength(128).IsRequired();
            entity.Property(x => x.CpfCriptografado).HasMaxLength(128);
            entity.Property(x => x.CpfIndice).HasMaxLength(64);
            entity.Property(x => x.EmailCriptografado).HasMaxLength(512);
            entity.Property(x => x.EmailIndice).HasMaxLength(64);
            entity.Property(x => x.TelefoneCriptografado).HasMaxLength(128).IsRequired();
            entity.Property(x => x.TelefoneIndice).HasMaxLength(64).IsRequired();
            entity.Property(x => x.NumeroTituloCriptografado).HasMaxLength(128);
            entity.Property(x => x.CategoriaTitulo).HasMaxLength(32).IsRequired();
            entity.HasIndex(x => x.CpfIndice);
            entity.HasIndex(x => x.EmailIndice);
            entity.HasIndex(x => x.TelefoneIndice);
        });

        modelBuilder.Entity<RecadastramentoEndereco>(entity =>
        {
            entity.ToTable("recadastramento_enderecos");
            entity.HasKey(x => x.RecadastramentoId);
            entity.Property(x => x.CepCriptografado).HasMaxLength(128).IsRequired();
            entity.Property(x => x.LogradouroCriptografado).HasMaxLength(512).IsRequired();
            entity.Property(x => x.NumeroCriptografado).HasMaxLength(128).IsRequired();
            entity.Property(x => x.ComplementoCriptografado).HasMaxLength(256);
            entity.Property(x => x.BairroCriptografado).HasMaxLength(512).IsRequired();
            entity.Property(x => x.CidadeCriptografada).HasMaxLength(512).IsRequired();
            entity.Property(x => x.UfCriptografada).HasMaxLength(128).IsRequired();
        });

        modelBuilder.Entity<RecadastramentoDependente>(entity =>
        {
            entity.ToTable("recadastramento_dependentes");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.NomeCriptografado).HasMaxLength(512).IsRequired();
            entity.Property(x => x.Parentesco).HasMaxLength(32).IsRequired();
            entity.Property(x => x.DataNascimentoCriptografada).HasMaxLength(128).IsRequired();
        });
    }
}
