using Microsoft.EntityFrameworkCore;
using MewgenicsCatalog.Models;

namespace MewgenicsCatalog.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<Cat> Cats => Set<Cat>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Cat>(entity =>
        {
            entity.Property(c => c.Name).HasMaxLength(50).IsRequired();
            entity.Property(c => c.CatClass).HasMaxLength(50).IsRequired();
            entity.HasIndex(c => c.Name);
        });
    }
}
