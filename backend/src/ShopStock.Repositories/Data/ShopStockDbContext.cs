using Microsoft.EntityFrameworkCore;
using ShopStock.Repositories.Entities;

namespace ShopStock.Repositories.Data;

public class ShopStockDbContext(DbContextOptions<ShopStockDbContext> options) : DbContext(options)
{
    public DbSet<Warehouse> Warehouses => Set<Warehouse>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Keys are "generated always as identity": the database alone hands out IDs (ADR-0003).
        modelBuilder.UseIdentityAlwaysColumns();

        // Each table's mapping lives in its own class in Data/Configurations.
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ShopStockDbContext).Assembly);
    }
}
