using ShopStock.Repositories.Entities;

namespace ShopStock.Repositories.Interfaces;

public interface IWarehouseRepository : IGenericRepository<Warehouse>
{
    /// <param name="code">Already normalized (trimmed, upper-case).</param>
    Task<bool> CodeExistsAsync(string code, CancellationToken cancellationToken = default);
}
