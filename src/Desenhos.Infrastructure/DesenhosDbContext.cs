using Desenhos.Domain;
using Microsoft.EntityFrameworkCore;

namespace Desenhos.Infrastructure;

public sealed class DesenhosDbContext(DbContextOptions<DesenhosDbContext> opcoes) : DbContext(opcoes)
{
    public DbSet<Desenho> Desenhos => Set<Desenho>();

    public DbSet<Revisao> Revisoes => Set<Revisao>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var desenho = modelBuilder.Entity<Desenho>();
        desenho.HasKey(item => item.Id);
        desenho.Property(item => item.Id).ValueGeneratedNever();
        desenho.Property(item => item.Codigo).HasMaxLength(Desenho.LimiteCodigo);
        desenho.Property(item => item.Titulo).HasMaxLength(Desenho.LimiteTitulo);
        desenho.HasIndex(item => item.Codigo).IsUnique();

        var revisao = modelBuilder.Entity<Revisao>();
        revisao.HasKey(item => item.Id);
        revisao.Property(item => item.Id).ValueGeneratedNever();
        revisao.Property(item => item.Codigo).HasMaxLength(Revisao.LimiteCodigo);
        revisao.Property(item => item.Situacao).HasConversion<string>().HasMaxLength(24).IsConcurrencyToken();
        revisao.Property(item => item.MotivoRejeicao).HasMaxLength(DecisaoRevisao.LimiteMotivo);
        revisao.HasOne<Desenho>().WithMany().HasForeignKey(item => item.DesenhoId).OnDelete(DeleteBehavior.Restrict);
        revisao.HasIndex(item => new { item.DesenhoId, item.Codigo }).IsUnique();
    }
}
