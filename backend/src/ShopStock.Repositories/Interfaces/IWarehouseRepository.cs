using ShopStock.Repositories.Entities;
using ShopStock.Repositories.Entities.Enums;

namespace ShopStock.Repositories.Interfaces;

public interface IWarehouseRepository : IGenericRepository<Warehouse>
{
    /// <summary>
    /// IDs of the active warehouses of one type. Their rows stay locked until the transaction ends, so two people
    /// cannot switch off the last two at the same moment. Call inside <see cref="IUnitOfWork.ExecuteInTransactionAsync"/>.
    /// </summary>
    Task<IReadOnlyList<long>> LockActiveIdsAsync(WarehouseType type, CancellationToken cancellationToken = default);
}
