using Microsoft.EntityFrameworkCore;
using ShopStock.Repositories.Data;
using ShopStock.Repositories.Data.Conversions;
using ShopStock.Repositories.Entities;
using ShopStock.Repositories.Entities.Enums;
using ShopStock.Repositories.Interfaces;

namespace ShopStock.Repositories.Implementations;

public sealed class WarehouseRepository(ShopStockDbContext context)
    : GenericRepository<Warehouse>(context), IWarehouseRepository
{
    public async Task<IReadOnlyList<long>> LockActiveIdsAsync(WarehouseType type, CancellationToken cancellationToken = default)
    {
        var typeText = SnakeCaseEnumConverter<WarehouseType>.ToText(type);

        // Always locked in the same order (by id), or two requests could each wait for the other forever (a deadlock).
        return await Context.Database
            .SqlQuery<long>($"SELECT id FROM warehouses WHERE type = {typeText} AND is_active ORDER BY id FOR UPDATE")
            .ToListAsync(cancellationToken);
    }
}
