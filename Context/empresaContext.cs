using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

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

    public virtual DbSet<movimentacao> movimentacao { get; set; }

    public virtual DbSet<produto> produto { get; set; }

    public virtual DbSet<usuario> usuario { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=empresa;TrustServerCertificate=True;Trusted_Connection=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<movimentacao>(entity =>
        {
            entity.HasKey(e => e.id_movimentacao).HasName("PK__moviment__A7C9B9D38E196481");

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
        });

        modelBuilder.Entity<produto>(entity =>
        {
            entity.HasKey(e => e.id_produto).HasName("PK__produto__BA38A6B8FA7ED878");

            entity.HasIndex(e => e.nome, "UQ__produto__6F71C0DCAF706CF5").IsUnique();

            entity.Property(e => e.data_cadastro).HasDefaultValueSql("(CONVERT([date],getdate()))");
            entity.Property(e => e.nome)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.valor_unitario).HasColumnType("decimal(10, 2)");
        });

        modelBuilder.Entity<usuario>(entity =>
        {
            entity.HasKey(e => e.id_usuario).HasName("PK__usuario__4E3E04ADDB4E4164");

            entity.Property(e => e.nome)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.tipo)
                .HasMaxLength(10)
                .IsUnicode(false);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
