using Microsoft.EntityFrameworkCore;

namespace Culinary.ConsoleApp.Data;

public class CulinaryDbContext : DbContext
{
    public CulinaryDbContext(DbContextOptions<CulinaryDbContext> options)
        : base(options)
    {
    }

    public DbSet<MenuItemEntity> MenuItems { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<MenuItemEntity>(entity =>
        {
            entity.HasKey(e => e.Id);
        });
    }
}
