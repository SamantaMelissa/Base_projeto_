using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using estrutura_prova2_saep.Domains;

namespace estrutura_prova2_saep.Contexts;

public partial class empresaContext : DbContext
{
    public empresaContext()
    {
    }

    public empresaContext(DbContextOptions<empresaContext> options)
        : base(options)
    {
    }

    public virtual DbSet<log_movimentacao> log_movimentacao { get; set; }

    public virtual DbSet<movimentacao> movimentacao { get; set; }

    public virtual DbSet<produto> produto { get; set; }

    public virtual DbSet<tipoUsuario> tipoUsuario { get; set; }

    public virtual DbSet<usuario> usuario { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=D12S31-1362957\\SQLEXPRESS;Database=empresa;Trusted_Connection=True;TrustServerCertificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<log_movimentacao>(entity =>
        {
            entity.HasKey(e => e.id_log).HasName("PK__log_movi__6CC851FE24C27A1D");

            entity.Property(e => e.data_alteracao).HasColumnType("datetime");

            entity.HasOne(d => d.id_movimentacaoNavigation).WithMany(p => p.log_movimentacao)
                .HasForeignKey(d => d.id_movimentacao)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("id_movimentacao");

            entity.HasOne(d => d.id_responsavelNavigation).WithMany(p => p.log_movimentacao)
                .HasForeignKey(d => d.id_responsavel)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("id_usuario_responsavel");
        });

        modelBuilder.Entity<movimentacao>(entity =>
        {
            entity.HasKey(e => e.id_movimentacao).HasName("PK__moviment__A7C9B9D333316A1A");

            entity.ToTable(tb => tb.HasTrigger("trg_movimentacao"));

            entity.Property(e => e.datetime_movimentacao)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.tipo)
                .HasMaxLength(10)
                .IsUnicode(false);

            entity.HasOne(d => d.id_produtoNavigation).WithMany(p => p.movimentacao)
                .HasForeignKey(d => d.id_produto)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_movimentacao_produto");

            entity.HasOne(d => d.id_responsavelNavigation).WithMany(p => p.movimentacao)
                .HasForeignKey(d => d.id_responsavel)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_responsavel");
        });

        modelBuilder.Entity<produto>(entity =>
        {
            entity.HasKey(e => e.id_produto).HasName("PK__produto__BA38A6B81EF3FCA0");

            entity.HasIndex(e => e.nome, "UQ__produto__6F71C0DC43E2FEE0").IsUnique();

            entity.Property(e => e.data_cadastro).HasDefaultValueSql("(CONVERT([date],getdate()))");
            entity.Property(e => e.nome)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.valor_unitario).HasColumnType("decimal(10, 2)");
        });

        modelBuilder.Entity<tipoUsuario>(entity =>
        {
            entity.HasKey(e => e.id_tipo_usuario).HasName("PK__tipoUsua__B17D78C885407C75");

            entity.Property(e => e.nomeTipo)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<usuario>(entity =>
        {
            entity.HasKey(e => e.id_usuario).HasName("PK__usuario__4E3E04ADD75A445E");

            entity.Property(e => e.email)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.nome)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.senha)
                .HasMaxLength(100)
                .IsUnicode(false);

            entity.HasOne(d => d.id_tipo_do_usuarioNavigation).WithMany(p => p.usuario)
                .HasForeignKey(d => d.id_tipo_do_usuario)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("id_tipo_usuario");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
