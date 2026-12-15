using ShopStock.Repositories.Common;
using ShopStock.Repositories.Entities;

namespace ShopStock.Repositories.Interfaces;

public interface ISupplierRepository : IGenericRepository<Supplier>
{
    /// <summary>One page of suppliers, ordered by name.</summary>
    /// <param name="text">Part of the name, in any case. Null or blank finds everything.</param>
    /// <param name="isActive">Null finds both.</param>
    Task<PagedResult<Supplier>> SearchAsync(
        string? text, bool? isActive, PageRequest page, CancellationToken cancellationToken = default);
}
