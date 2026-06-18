using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using estrutura_prova2_saep.Models.Domains;

namespace estrutura_prova2_saep.Models.Contexts;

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
        => optionsBuilder.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=empresa;Trusted_Connection=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<movimentacao>(entity =>
        {
            entity.HasKey(e => e.id_movimentacao).HasName("PK__moviment__A7C9B9D34FCA60C2");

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
            entity.HasKey(e => e.id_produto).HasName("PK__produto__BA38A6B83D9C697E");

            entity.HasIndex(e => e.nome, "UQ__produto__6F71C0DC34C02D39").IsUnique();

            entity.Property(e => e.data_cadastro).HasDefaultValueSql("(CONVERT([date],getdate()))");
            entity.Property(e => e.nome)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.valor_unitario).HasColumnType("decimal(10, 2)");
        });

        modelBuilder.Entity<usuario>(entity =>
        {
            entity.HasKey(e => e.id_usuario).HasName("PK__usuario__4E3E04ADF28AA1F1");

            entity.HasIndex(e => e.nome, "UQ__usuario__6F71C0DC7837F08A").IsUnique();

            entity.HasIndex(e => e.email, "UQ__usuario__AB6E6164C079A1A1").IsUnique();

            entity.HasIndex(e => e.senha, "UQ__usuario__D8D98E828D517118").IsUnique();

            entity.Property(e => e.email).HasMaxLength(100);
            entity.Property(e => e.nome).HasMaxLength(100);
            entity.Property(e => e.senha).HasMaxLength(100);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
