using Microsoft.EntityFrameworkCore;
using ShopStock.Repositories.Entities;
using ShopStock.Repositories.Entities.Enums;

namespace ShopStock.Repositories.Data;

/// <summary>Applies pending migrations and inserts the rows the system cannot start without.</summary>
public static class DbInitializer
{
    public static async Task InitializeAsync(ShopStockDbContext context, TimeProvider clock, CancellationToken cancellationToken = default)
    {
        await context.Database.MigrateAsync(cancellationToken);
        await SeedWarehousesAsync(context, clock, cancellationToken);
    }

    // US-04: the system starts with one warehouse of each type.
    private static async Task SeedWarehousesAsync(ShopStockDbContext context, TimeProvider clock, CancellationToken cancellationToken)
    {
        if (await context.Warehouses.AnyAsync(cancellationToken))
        {
            return;
        }

        var now = clock.GetUtcNow().UtcDateTime;
        context.Warehouses.AddRange(
            new Warehouse { Code = "MAIN", Name = "Kho chính", Type = WarehouseType.Sellable, CreatedAt = now },
            new Warehouse { Code = "RETURNS", Name = "Kho chờ kiểm hàng trả", Type = WarehouseType.ReturnHold, CreatedAt = now },
            new Warehouse { Code = "DAMAGED", Name = "Kho hàng hỏng", Type = WarehouseType.Damaged, CreatedAt = now });
        await context.SaveChangesAsync(cancellationToken);
    }
}
