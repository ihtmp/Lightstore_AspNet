using LightStoreAspNet.Models;
using Microsoft.EntityFrameworkCore;

namespace LightStoreAspNet.Data;

/// <summary>EF Core context backed by a local SQLite file (lightstore.db).</summary>
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Product> Products => Set<Product>();
    public DbSet<UserAccount> Users => Set<UserAccount>();
    public DbSet<ContactMessage> Messages => Set<ContactMessage>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<UserAccount>()
            .HasIndex(u => u.Email)
            .IsUnique();

        modelBuilder.Entity<Product>()
            .Property(p => p.Price)
            .HasColumnType("REAL");
    }
}
