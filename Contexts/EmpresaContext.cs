using System;
using System.Collections.Generic;
using estrutura_prova2_saep.Models;
using Microsoft.EntityFrameworkCore;

namespace estrutura_prova2_saep.Context;

public partial class EmpresaContext : DbContext
{
    public EmpresaContext()
    {
    }

    public EmpresaContext(DbContextOptions<EmpresaContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Movimentacao> Movimentacao { get; set; }

    public virtual DbSet<Produto> Produto { get; set; }

    public virtual DbSet<TipoUsuario> TipoUsuario { get; set; }

    public virtual DbSet<Usuario> Usuario { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=D03S30-1313845\\SQLEXPRESS;Database=empresa;TrustServerCertificate=True;Trusted_Connection=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Movimentacao>(entity =>
        {
            entity.HasKey(e => e.IdMovimentacao).HasName("PK__moviment__A7C9B9D3D56E609D");

            entity.ToTable("movimentacao");

            entity.Property(e => e.IdMovimentacao).HasColumnName("id_movimentacao");
            entity.Property(e => e.DatetimeMovimentacao)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("datetime_movimentacao");
            entity.Property(e => e.IdProduto).HasColumnName("id_produto");
            entity.Property(e => e.Quantidade).HasColumnName("quantidade");
            entity.Property(e => e.Tipo)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("tipo");

            entity.HasOne(d => d.IdProdutoNavigation).WithMany(p => p.Movimentacao)
                .HasForeignKey(d => d.IdProduto)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_movimentacao_produto");
        });

        modelBuilder.Entity<Produto>(entity =>
        {
            entity.HasKey(e => e.IdProduto).HasName("PK__produto__BA38A6B8A01A9CF6");

            entity.ToTable("produto");

            entity.HasIndex(e => e.Nome, "UQ__produto__6F71C0DC7C0D8533").IsUnique();

            entity.Property(e => e.IdProduto).HasColumnName("id_produto");
            entity.Property(e => e.DataCadastro)
                .HasDefaultValueSql("(CONVERT([date],getdate()))")
                .HasColumnName("data_cadastro");
            entity.Property(e => e.MaximoEstoque).HasColumnName("maximo_estoque");
            entity.Property(e => e.MinimoEstoque).HasColumnName("minimo_estoque");
            entity.Property(e => e.Nome)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("nome");
            entity.Property(e => e.QuantidadeEstoque).HasColumnName("quantidade_estoque");
            entity.Property(e => e.ValorUnitario)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("valor_unitario");
        });

        modelBuilder.Entity<TipoUsuario>(entity =>
        {
            entity.HasKey(e => e.IdTipoUsuario).HasName("PK__tipoUsua__B17D78C8AC038C49");

            entity.ToTable("tipoUsuario");

            entity.HasIndex(e => e.NomeTipoUsuario, "UQ__tipoUsua__9FB54AEB11552563").IsUnique();

            entity.Property(e => e.IdTipoUsuario).HasColumnName("id_tipo_usuario");
            entity.Property(e => e.NomeTipoUsuario)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("nome_tipo_usuario");
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.IdUsuario).HasName("PK__usuario__4E3E04ADEC0ABE27");

            entity.ToTable("usuario");

            entity.HasIndex(e => e.Email, "UQ__usuario__AB6E6164CEFD9528").IsUnique();

            entity.Property(e => e.IdUsuario).HasColumnName("id_usuario");
            entity.Property(e => e.Email)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("email");
            entity.Property(e => e.IdTipoUsuario).HasColumnName("id_tipo_usuario");
            entity.Property(e => e.Nome)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("nome");
            entity.Property(e => e.Senha)
                .HasMaxLength(32)
                .HasColumnName("senha");

            entity.HasOne(d => d.IdTipoUsuarioNavigation).WithMany(p => p.Usuario)
                .HasForeignKey(d => d.IdTipoUsuario)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_tipo_usuario");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
