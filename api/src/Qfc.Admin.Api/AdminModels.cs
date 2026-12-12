using Microsoft.EntityFrameworkCore;

namespace Qfc.Admin.Api;

public enum PerfilAdmin { Administrador, Secretaria, Diretoria }
public enum CanalCodigo { Email, WhatsApp }

public sealed class UsuarioAdmin
{
    public Guid Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Telefone { get; set; }
    public PerfilAdmin Perfil { get; set; }
    public string SenhaHash { get; set; } = string.Empty;
    public bool Ativo { get; set; } = true;
    public bool DeveTrocarSenha { get; set; } = true;
    public int TentativasFalhas { get; set; }
    public DateTimeOffset? BloqueadoAte { get; set; }
    public DateTimeOffset CriadoEm { get; set; }
    public DateTimeOffset? UltimoAcessoEm { get; set; }
    public List<CodigoLogin> CodigosLogin { get; set; } = [];
}

public sealed class CodigoLogin
{
    public Guid Id { get; set; }
    public Guid UsuarioId { get; set; }
    public string CodigoHash { get; set; } = string.Empty;
    public CanalCodigo Canal { get; set; }
    public DateTimeOffset ExpiraEm { get; set; }
    public DateTimeOffset CriadoEm { get; set; }
    public int Tentativas { get; set; }
    public DateTimeOffset? UsadoEm { get; set; }
    public UsuarioAdmin Usuario { get; set; } = null!;
}

public sealed class AdminDbContext(DbContextOptions<AdminDbContext> options) : DbContext(options)
{
    public DbSet<UsuarioAdmin> Usuarios => Set<UsuarioAdmin>();
    public DbSet<CodigoLogin> CodigosLogin => Set<CodigoLogin>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<UsuarioAdmin>(entity =>
        {
            entity.ToTable("usuarios");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).HasColumnName("id");
            entity.Property(x => x.Nome).HasColumnName("nome").HasMaxLength(120).IsRequired();
            entity.Property(x => x.Email).HasColumnName("email").HasMaxLength(254).IsRequired();
            entity.Property(x => x.Telefone).HasColumnName("telefone").HasMaxLength(20);
            entity.Property(x => x.Perfil).HasColumnName("perfil").HasConversion<string>().HasMaxLength(20).IsRequired();
            entity.Property(x => x.SenhaHash).HasColumnName("senha_hash").HasMaxLength(512).IsRequired();
            entity.Property(x => x.Ativo).HasColumnName("ativo");
            entity.Property(x => x.DeveTrocarSenha).HasColumnName("deve_trocar_senha");
            entity.Property(x => x.TentativasFalhas).HasColumnName("tentativas_falhas");
            entity.Property(x => x.BloqueadoAte).HasColumnName("bloqueado_ate");
            entity.Property(x => x.CriadoEm).HasColumnName("criado_em");
            entity.Property(x => x.UltimoAcessoEm).HasColumnName("ultimo_acesso_em");
            entity.HasIndex(x => x.Email).IsUnique();
        });
        modelBuilder.Entity<CodigoLogin>(entity =>
        {
            entity.ToTable("codigos_login");
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => new { x.UsuarioId, x.ExpiraEm });
            entity.Property(x => x.Id).HasColumnName("id");
            entity.Property(x => x.UsuarioId).HasColumnName("usuario_id");
            entity.Property(x => x.CodigoHash).HasColumnName("codigo_hash").HasMaxLength(128).IsRequired();
            entity.Property(x => x.Canal).HasColumnName("canal").HasConversion<string>().HasMaxLength(20).IsRequired();
            entity.Property(x => x.ExpiraEm).HasColumnName("expira_em");
            entity.Property(x => x.CriadoEm).HasColumnName("criado_em");
            entity.Property(x => x.Tentativas).HasColumnName("tentativas");
            entity.Property(x => x.UsadoEm).HasColumnName("usado_em");
            entity.HasOne(x => x.Usuario).WithMany(x => x.CodigosLogin).HasForeignKey(x => x.UsuarioId).OnDelete(DeleteBehavior.Cascade);
        });
    }
}

public sealed record LoginRequest(string Email, string Senha);
public sealed record VerificarCodigoRequest(string Codigo);
public sealed record TrocarSenhaRequest(string SenhaAtual, string NovaSenha);
public sealed record LoginResponse(bool CodigoEnviado, bool DeveTrocarSenha, string Canal, bool RequerCodigo = true, UsuarioSessao? Sessao = null, string? CsrfToken = null);
public sealed record UsuarioSessao(Guid Id, string Nome, PerfilAdmin Perfil, bool DeveTrocarSenha);
public sealed record RecadastramentoFiltro(string? Status, DateTimeOffset? De, DateTimeOffset? Ate, string? Busca, int Pagina = 1, int Tamanho = 20);
public sealed record AlterarStatusRequest(string Status, string? Observacao);
public sealed record EditarRecadastramentoRequest(string? Nome, string? Cpf, string? Email, string? Telefone, string? NumeroTitulo, string? CategoriaTitulo, string? Cep, string? Logradouro, string? Numero, string? Complemento, string? Bairro, string? Cidade, string? Uf, string? ObservacaoInterna);
public sealed record CriarUsuarioRequest(string Nome, string Email, string? Telefone, string Perfil);
public sealed record AlterarPerfilRequest(string Perfil);
