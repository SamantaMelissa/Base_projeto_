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

    public virtual DbSet<TipoMovimentacao> TipoMovimentacao { get; set; }

    public virtual DbSet<TipoUsuario> TipoUsuario { get; set; }

    public virtual DbSet<Usuario> Usuario { get; set; }

    public virtual DbSet<movimentacao> movimentacao { get; set; }

    public virtual DbSet<produto> produto { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=D06S31-1313863\\SQLEXPRRESS;Database=empresa;Trusted_Connection=True;TrustServerCertificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TipoMovimentacao>(entity =>
        {
            entity.HasKey(e => e.TipoMovimentacaoID).HasName("PK__TipoMovi__F3985C772E384A80");

            entity.HasIndex(e => e.NomeTipo, "UQ__TipoMovi__7859A10A286F64CF").IsUnique();

            entity.Property(e => e.TipoMovimentacaoID).HasDefaultValueSql("(newid())");
            entity.Property(e => e.NomeTipo)
                .HasMaxLength(20)
                .IsUnicode(false);
        });

        modelBuilder.Entity<TipoUsuario>(entity =>
        {
            entity.HasKey(e => e.TipoUsuarioID).HasName("PK__TipoUsua__7F22C7029906177D");

            entity.HasIndex(e => e.NomeTipo, "UQ__TipoUsua__7859A10ABC5D653D").IsUnique();

            entity.Property(e => e.TipoUsuarioID).HasDefaultValueSql("(newid())");
            entity.Property(e => e.NomeTipo)
                .HasMaxLength(20)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.UsuarioID).HasName("PK__Usuario__2B3DE79804DB6A50");

            entity.HasIndex(e => e.Email, "UQ__Usuario__A9D1053469DFAF29").IsUnique();

            entity.Property(e => e.UsuarioID).HasDefaultValueSql("(newid())");
            entity.Property(e => e.Email)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.Nome)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Senha).HasMaxLength(32);

            entity.HasOne(d => d.TipoUsuario).WithMany(p => p.Usuario)
                .HasForeignKey(d => d.TipoUsuarioID)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("Fk_TipoUsuario");
        });

        modelBuilder.Entity<movimentacao>(entity =>
        {
            entity.HasKey(e => e.id_movimentacao).HasName("PK__moviment__A7C9B9D39641631E");

            entity.Property(e => e.id_movimentacao).HasDefaultValueSql("(newid())");
            entity.Property(e => e.datetime_movimentacao)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            entity.HasOne(d => d.produto).WithMany(p => p.movimentacao)
                .HasForeignKey(d => d.produto_ID)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("Fk_ProdutoID");

            entity.HasOne(d => d.tipo_movimentacao).WithMany(p => p.movimentacao)
                .HasForeignKey(d => d.tipo_movimentacaoID)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("Fk_TipoMovimentacaoID");

            entity.HasOne(d => d.usuario_responsavel).WithMany(p => p.movimentacao)
                .HasForeignKey(d => d.usuario_responsavelID)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("Fk_UsuarioResponsavel");
        });

        modelBuilder.Entity<produto>(entity =>
        {
            entity.HasKey(e => e.id_produto).HasName("PK__produto__BA38A6B8389AB7AF");

            entity.HasIndex(e => e.nome, "UQ__produto__6F71C0DC62DAC42D").IsUnique();

            entity.Property(e => e.id_produto).HasDefaultValueSql("(newid())");
            entity.Property(e => e.data_cadastro).HasDefaultValueSql("(CONVERT([date],getdate()))");
            entity.Property(e => e.nome)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.valor_unitario).HasColumnType("decimal(10, 2)");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
