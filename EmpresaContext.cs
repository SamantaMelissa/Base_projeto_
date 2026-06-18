using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace estrutura_prova2_saep;

public partial class EmpresaContext : DbContext
{
    public EmpresaContext()
    {
    }

    public EmpresaContext(DbContextOptions<EmpresaContext> options)
        : base(options)
    {
    }

    public virtual DbSet<LogMovimentacao> LogMovimentacaos { get; set; }

    public virtual DbSet<Movimentacao> Movimentacaos { get; set; }

    public virtual DbSet<Produto> Produtos { get; set; }

    public virtual DbSet<Usuario> Usuarios { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=empresa;Trusted_Connection=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<LogMovimentacao>(entity =>
        {
            entity.HasKey(e => e.IdLogMovimentacao).HasName("PK__LogMovim__EDF28B0FA09F568D");

            entity.ToTable("LogMovimentacao");

            entity.Property(e => e.IdLogMovimentacao).HasColumnName("id_logMovimentacao");
            entity.Property(e => e.DatetimeLog)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("datetimeLog");
            entity.Property(e => e.IdMovimentacao).HasColumnName("id_movimentacao");
            entity.Property(e => e.IdUsuario).HasColumnName("id_Usuario");
            entity.Property(e => e.Quantidade).HasColumnName("quantidade");

            entity.HasOne(d => d.IdMovimentacaoNavigation).WithMany(p => p.LogMovimentacaos)
                .HasForeignKey(d => d.IdMovimentacao)
                .HasConstraintName("FK__LogMovime__id_mo__6754599E");

            entity.HasOne(d => d.IdUsuarioNavigation).WithMany(p => p.LogMovimentacaos)
                .HasForeignKey(d => d.IdUsuario)
                .HasConstraintName("FK__LogMovime__id_Us__68487DD7");
        });

        modelBuilder.Entity<Movimentacao>(entity =>
        {
            entity.HasKey(e => e.IdMovimentacao).HasName("PK__moviment__A7C9B9D393DAF078");

            entity.ToTable("movimentacao");

            entity.Property(e => e.IdMovimentacao).HasColumnName("id_movimentacao");
            entity.Property(e => e.DatetimeMovimentacao)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("datetime_movimentacao");
            entity.Property(e => e.IdProduto).HasColumnName("id_produto");
            entity.Property(e => e.Quantidade).HasColumnName("quantidade");
            entity.Property(e => e.Tipo)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("tipo");

            entity.HasOne(d => d.IdProdutoNavigation).WithMany(p => p.Movimentacaos)
                .HasForeignKey(d => d.IdProduto)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_movimentacao_produto");
        });

        modelBuilder.Entity<Produto>(entity =>
        {
            entity.HasKey(e => e.IdProduto).HasName("PK__produto__BA38A6B8C84CE9DF");

            entity.ToTable("produto");

            entity.HasIndex(e => e.Nome, "UQ__produto__6F71C0DC8278A5C1").IsUnique();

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

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.IdUsuario).HasName("PK__usuario__4E3E04AD352B0235");

            entity.ToTable("usuario");

            entity.Property(e => e.IdUsuario).HasColumnName("id_usuario");
            entity.Property(e => e.Nome)
                .HasMaxLength(50)
                .HasColumnName("nome");
            entity.Property(e => e.TipoUsario)
                .HasMaxLength(20)
                .HasColumnName("tipoUsario");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
