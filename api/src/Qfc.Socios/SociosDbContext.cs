using Microsoft.EntityFrameworkCore;

namespace Qfc.Socios;

public sealed class SociosDbContext(DbContextOptions<SociosDbContext> options) : DbContext(options)
{
    public DbSet<Recadastramento> Recadastramentos => Set<Recadastramento>();
    public DbSet<RecadastramentoTitular> RecadastramentoTitulares => Set<RecadastramentoTitular>();
    public DbSet<RecadastramentoEndereco> RecadastramentoEnderecos => Set<RecadastramentoEndereco>();
    public DbSet<RecadastramentoDependente> RecadastramentoDependentes => Set<RecadastramentoDependente>();
    public DbSet<RecadastramentoHistorico> RecadastramentoHistoricos => Set<RecadastramentoHistorico>();
    public DbSet<RecadastramentoSequencia> RecadastramentoSequencias => Set<RecadastramentoSequencia>();
    public DbSet<RecadastramentoEmail> RecadastramentoEmails => Set<RecadastramentoEmail>();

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
            entity.Property(x => x.ObservacoesInternasCriptografada).HasColumnName("observacoes_internas_criptografada").HasMaxLength(4000);
            entity.Property(x => x.AssociadoId).HasColumnName("associado_id");
            entity.Property(x => x.AprovacaoTipoTituloId).HasColumnName("aprovacao_tipo_titulo_id");
            entity.Property(x => x.AprovacaoNumeroTituloCriptografado).HasColumnName("aprovacao_numero_titulo_criptografado").HasMaxLength(256);
            entity.Property(x => x.AprovacaoEmAndamento).HasColumnName("aprovacao_em_andamento");
            entity.Property(x => x.AprovacaoChave).HasColumnName("aprovacao_chave").HasMaxLength(200);
            entity.Property(x => x.AprovacaoPayloadCriptografado).HasColumnName("aprovacao_payload_criptografado").HasMaxLength(16000);
            entity.Property(x => x.UltimaFalhaAprovacao).HasColumnName("ultima_falha_aprovacao").HasMaxLength(1000);
            entity.Property(x => x.UltimaFalhaAprovacaoEm).HasColumnName("ultima_falha_aprovacao_em");
            entity.HasOne(x => x.Titular).WithOne(x => x.Recadastramento).HasForeignKey<RecadastramentoTitular>(x => x.RecadastramentoId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(x => x.Endereco).WithOne(x => x.Recadastramento).HasForeignKey<RecadastramentoEndereco>(x => x.RecadastramentoId).OnDelete(DeleteBehavior.Cascade);
            entity.HasMany(x => x.Dependentes).WithOne(x => x.Recadastramento).HasForeignKey(x => x.RecadastramentoId).OnDelete(DeleteBehavior.Cascade);
            entity.HasMany(x => x.Historico).WithOne(x => x.Recadastramento).HasForeignKey(x => x.RecadastramentoId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<RecadastramentoSequencia>(entity =>
        {
            entity.ToTable("recadastramento_sequencias");
            entity.HasKey(x => x.Ano);
            entity.Property(x => x.Ano).HasColumnName("ano");
            entity.Property(x => x.UltimoNumero).HasColumnName("ultimo_numero");
        });

        modelBuilder.Entity<RecadastramentoEmail>(entity =>
        {
            entity.ToTable("recadastramento_emails");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).HasColumnName("id");
            entity.Property(x => x.RecadastramentoId).HasColumnName("recadastramento_id");
            entity.Property(x => x.DestinatarioCriptografado).HasColumnName("destinatario_criptografado").HasMaxLength(512).IsRequired();
            entity.Property(x => x.Assunto).HasColumnName("assunto").HasMaxLength(200).IsRequired();
            entity.Property(x => x.ConteudoHtmlCriptografado).HasColumnName("conteudo_html_criptografado").IsRequired();
            entity.Property(x => x.ConteudoTextoCriptografado).HasColumnName("conteudo_texto_criptografado").IsRequired();
            entity.Property(x => x.Status).HasColumnName("status").HasMaxLength(20).IsRequired();
            entity.Property(x => x.Tentativas).HasColumnName("tentativas");
            entity.Property(x => x.CriadoEm).HasColumnName("criado_em");
            entity.Property(x => x.EnviadoEm).HasColumnName("enviado_em");
            entity.Property(x => x.UltimoErro).HasColumnName("ultimo_erro").HasMaxLength(500);
            entity.HasOne(x => x.Recadastramento).WithMany().HasForeignKey(x => x.RecadastramentoId).OnDelete(DeleteBehavior.Cascade);
            entity.HasIndex(x => new { x.Status, x.CriadoEm });
        });

        modelBuilder.Entity<RecadastramentoTitular>(entity =>
        {
            entity.ToTable("recadastramento_titulares");
            entity.HasKey(x => x.RecadastramentoId);
            entity.Property(x => x.NomeCriptografado).HasMaxLength(512).IsRequired();
            entity.Property(x => x.NomeIndice).HasColumnName("nome_indice").HasMaxLength(64).IsRequired();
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
            entity.HasIndex(x => x.NomeIndice);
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

        modelBuilder.Entity<RecadastramentoHistorico>(entity =>
        {
            entity.ToTable("recadastramento_historico");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).HasColumnName("id");
            entity.Property(x => x.RecadastramentoId).HasColumnName("recadastramento_id");
            entity.Property(x => x.StatusAnterior).HasColumnName("status_anterior");
            entity.Property(x => x.StatusNovo).HasColumnName("status_novo");
            entity.Property(x => x.Observacao).HasColumnName("observacao");
            entity.Property(x => x.AlteradoPor).HasColumnName("alterado_por");
            entity.Property(x => x.AlteradoEm).HasColumnName("alterado_em");
            entity.Property(x => x.Observacao).HasMaxLength(1000);
            entity.Property(x => x.Tipo).HasColumnName("tipo").HasMaxLength(32).IsRequired();
            entity.Property(x => x.CamposAlterados).HasColumnName("campos_alterados").HasMaxLength(1000);
            entity.Property(x => x.AlteradoPor).HasMaxLength(80);
            entity.HasIndex(x => new { x.RecadastramentoId, x.AlteradoEm });
        });
    }
}
