using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ShopStock.Repositories.Entities;

namespace ShopStock.Repositories.Data;

/// <remarks>Identity's base without role tables: a user has one role, kept in <c>users.role</c> (ADR-0007).</remarks>
public class ShopStockDbContext(DbContextOptions<ShopStockDbContext> options) : IdentityUserContext<User, long>(options)
{
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

    public DbSet<Warehouse> Warehouses => Set<Warehouse>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Identity's own mapping first, so the configurations below can rename and tighten it.
        base.OnModelCreating(modelBuilder);

        // Keys are "generated always as identity": the database alone hands out IDs (ADR-0003).
        modelBuilder.UseIdentityAlwaysColumns();

        // Each table's mapping lives in its own class in Data/Configurations.
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ShopStockDbContext).Assembly);
    }
}
