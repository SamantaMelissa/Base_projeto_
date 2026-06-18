using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using estrutura_prova2_saep.Models;

namespace estrutura_prova2_saep.Context;

public partial class empresaContext : DbContext
{
    public empresaContext()
    {
    }

    public empresaContext(DbContextOptions<empresaContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Movimentacao> movimentacaos { get; set; }

    public virtual DbSet<Produto> produtos { get; set; }

    public virtual DbSet<Usuario> usuarios { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=empresa;Trusted_Connection=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Movimentacao>(entity =>
        {
            entity.HasKey(e => e.id_movimentacao).HasName("PK__moviment__A7C9B9D32F900C17");

            entity.ToTable("movimentacao");

            entity.Property(e => e.datetime_movimentacao)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.tipo)
                .HasMaxLength(10)
                .IsUnicode(false);

            entity.HasOne(d => d.id_produtoNavigation).WithMany(p => p.movimentacaos)
                .HasForeignKey(d => d.id_produto)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_movimentacao_produto");

            entity.HasOne(d => d.id_usuarioNavigation).WithMany(p => p.movimentacaos)
                .HasForeignKey(d => d.id_usuario)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_movimentacao_usuario");
        });

        modelBuilder.Entity<Produto>(entity =>
        {
            entity.HasKey(e => e.id_produto).HasName("PK__produto__BA38A6B88E402395");

            entity.ToTable("produto");

            entity.HasIndex(e => e.nome, "UQ__produto__6F71C0DC45C91452").IsUnique();

            entity.Property(e => e.data_cadastro).HasDefaultValueSql("(CONVERT([date],getdate()))");
            entity.Property(e => e.nome)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.valor_unitario).HasColumnType("decimal(10, 2)");
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.id_usuario).HasName("PK__usuario__4E3E04ADC7673F60");

            entity.ToTable("usuario");

            entity.Property(e => e.nome_usuario)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.tipo_usuario)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
