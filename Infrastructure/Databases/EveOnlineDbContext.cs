using AngelCastillo_20251900173_EveOnlineApi.Entities;
using Microsoft.EntityFrameworkCore;

namespace AngelCastillo_20251900173_EveOnlineApi.Infrastructure.Databases;

public class EveOnlineDbContext : DbContext
{
    public EveOnlineDbContext(DbContextOptions<EveOnlineDbContext> options) : base(options)
    {
    }

    public DbSet<Categoria> Categorias => Set<Categoria>();
    public DbSet<Nave> Naves => Set<Nave>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Categoria>(entity =>
        {
            entity.ToTable("Categorias");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Nombre).HasMaxLength(100).IsRequired();
            entity.Property(x => x.Activo).HasDefaultValue(true);
        });

        modelBuilder.Entity<Nave>(entity =>
        {
            entity.ToTable("Naves");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Nombre).HasMaxLength(150).IsRequired();
            entity.Property(x => x.Descripcion).HasMaxLength(300).IsRequired();
            entity.Property(x => x.Activo).HasDefaultValue(true);

            entity.HasOne(x => x.Categoria)
                .WithMany()
                .HasForeignKey(x => x.CategoriaId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
