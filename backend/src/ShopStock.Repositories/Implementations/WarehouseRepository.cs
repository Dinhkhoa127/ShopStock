using Microsoft.EntityFrameworkCore;
using ShopStock.Repositories.Data;
using ShopStock.Repositories.Entities;
using ShopStock.Repositories.Interfaces;

namespace ShopStock.Repositories.Implementations;

public sealed class WarehouseRepository(ShopStockDbContext context)
    : GenericRepository<Warehouse>(context), IWarehouseRepository
{
    public Task<bool> CodeExistsAsync(string code, CancellationToken cancellationToken = default) =>
        DbSet.AnyAsync(warehouse => warehouse.Code == code, cancellationToken);
}
