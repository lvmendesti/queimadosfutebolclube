using Microsoft.EntityFrameworkCore;

namespace Qfc.Associados;

public sealed class AssociadosDbContext(DbContextOptions<AssociadosDbContext> options) : DbContext(options)
{
    public DbSet<TipoTitulo> TiposTitulo => Set<TipoTitulo>();
    public DbSet<Associado> Associados => Set<Associado>();
    public DbSet<AssociadoDependente> AssociadoDependentes => Set<AssociadoDependente>();
    public DbSet<AssociadoRecadastramento> AssociadoRecadastramentos => Set<AssociadoRecadastramento>();
    public DbSet<IdempotenciaAssociado> Idempotencias => Set<IdempotenciaAssociado>();
    public DbSet<EmailOutbox> Emails => Set<EmailOutbox>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TipoTitulo>(e => { e.ToTable("tipos_titulo"); e.HasKey(x => x.Id); e.HasIndex(x => x.Codigo).IsUnique(); e.HasIndex(x => x.Nome).IsUnique(); e.Property(x => x.Codigo).HasMaxLength(40).IsRequired(); e.Property(x => x.Nome).HasMaxLength(120).IsRequired(); });
        modelBuilder.Entity<Associado>(e => { e.ToTable("associados"); e.HasKey(x => x.Id); e.HasIndex(x => x.CpfHmac).IsUnique(); e.HasIndex(x => new { x.TipoTituloId, x.NumeroTitulo }).IsUnique(); e.Property(x => x.NomeCriptografado).IsRequired(); e.Property(x => x.CpfCriptografado).IsRequired(); e.Property(x => x.CpfHmac).HasMaxLength(64).IsRequired(); e.Property(x => x.NumeroTitulo).HasMaxLength(40).IsRequired(); e.HasOne(x => x.TipoTitulo).WithMany().HasForeignKey(x => x.TipoTituloId).OnDelete(DeleteBehavior.Restrict); });
        modelBuilder.Entity<AssociadoDependente>(e => { e.ToTable("associado_dependentes"); e.HasKey(x => x.Id); e.HasOne(x => x.Associado).WithMany(x => x.Dependentes).HasForeignKey(x => x.AssociadoId).OnDelete(DeleteBehavior.Restrict); });
        modelBuilder.Entity<AssociadoRecadastramento>(e => { e.ToTable("associado_recadastramentos"); e.HasKey(x => x.Id); e.HasIndex(x => x.RecadastramentoId).IsUnique(); e.HasOne(x => x.Associado).WithMany(x => x.Recadastramentos).HasForeignKey(x => x.AssociadoId).OnDelete(DeleteBehavior.Restrict); });
        modelBuilder.Entity<IdempotenciaAssociado>(e => { e.ToTable("idempotencias_associados"); e.HasKey(x => x.Chave); e.Property(x => x.Chave).HasMaxLength(200); e.HasOne(x => x.Associado).WithMany().HasForeignKey(x => x.AssociadoId).OnDelete(DeleteBehavior.Restrict); });
        modelBuilder.Entity<EmailOutbox>(e => { e.ToTable("email_outbox"); e.HasKey(x => x.Id); e.HasOne(x => x.Associado).WithMany().HasForeignKey(x => x.AssociadoId).OnDelete(DeleteBehavior.Restrict); e.Property(x => x.Status).HasMaxLength(30).IsRequired(); e.Property(x => x.Tipo).HasMaxLength(50).IsRequired(); });
    }
}

public sealed class TipoTitulo { public Guid Id { get; set; } public string Codigo { get; set; } = ""; public string Nome { get; set; } = ""; public bool Ativo { get; set; } = true; public DateTimeOffset CriadoEm { get; set; } public DateTimeOffset AtualizadoEm { get; set; } }
public sealed class Associado
{
    public Guid Id { get; set; } public Guid TipoTituloId { get; set; } public TipoTitulo TipoTitulo { get; set; } = null!; public string NumeroTitulo { get; set; } = ""; public string NomeCriptografado { get; set; } = ""; public string NomeHmac { get; set; } = ""; public string CpfCriptografado { get; set; } = ""; public string CpfHmac { get; set; } = ""; public string DataNascimentoCriptografada { get; set; } = ""; public string? EmailCriptografado { get; set; } public string? EmailHmac { get; set; } public string TelefoneCriptografado { get; set; } = ""; public string TelefoneHmac { get; set; } = ""; public string EnderecoCriptografado { get; set; } = ""; public bool Ativo { get; set; } = true; public DateTimeOffset CriadoEm { get; set; } public DateTimeOffset AtualizadoEm { get; set; } public List<AssociadoDependente> Dependentes { get; set; } = []; public List<AssociadoRecadastramento> Recadastramentos { get; set; } = [];
}
public sealed class AssociadoDependente { public Guid Id { get; set; } public Guid AssociadoId { get; set; } public Associado Associado { get; set; } = null!; public string NomeCriptografado { get; set; } = ""; public string DataNascimentoCriptografada { get; set; } = ""; public string Parentesco { get; set; } = ""; public bool Ativo { get; set; } = true; public DateTimeOffset CriadoEm { get; set; } }
public sealed class AssociadoRecadastramento { public Guid Id { get; set; } public Guid AssociadoId { get; set; } public Associado Associado { get; set; } = null!; public Guid RecadastramentoId { get; set; } public DateTimeOffset AprovadoEm { get; set; } public Guid ResponsavelUsuarioId { get; set; } }
public sealed class IdempotenciaAssociado { public string Chave { get; set; } = ""; public string RequestHash { get; set; } = ""; public Guid AssociadoId { get; set; } public Associado Associado { get; set; } = null!; public DateTimeOffset CriadoEm { get; set; } }
public sealed class EmailOutbox { public Guid Id { get; set; } public Guid AssociadoId { get; set; } public Associado Associado { get; set; } = null!; public string Tipo { get; set; } = ""; public string DestinatarioCriptografado { get; set; } = ""; public string Assunto { get; set; } = ""; public string ConteudoHtmlCriptografado { get; set; } = ""; public string ConteudoTextoCriptografado { get; set; } = ""; public string Status { get; set; } = "Pendente"; public int Tentativas { get; set; } public DateTimeOffset AgendadoEm { get; set; } public DateTimeOffset? EnviadoEm { get; set; } public string? UltimoErro { get; set; } public DateTimeOffset CriadoEm { get; set; } }
