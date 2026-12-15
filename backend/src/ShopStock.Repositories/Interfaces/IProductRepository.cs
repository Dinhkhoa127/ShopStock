using ShopStock.Repositories.Common;
using ShopStock.Repositories.Entities;
using ShopStock.Repositories.Entities.Enums;

namespace ShopStock.Repositories.Interfaces;

public interface IProductRepository : IGenericRepository<Product>
{
    /// <summary>One page of products, ordered by name (FR-PRD-02).</summary>
    /// <param name="text">Part of the name, SKU or barcode, in any case. Null or blank finds everything.</param>
    /// <param name="status">Null finds both active and inactive products.</param>
    Task<PagedResult<Product>> SearchAsync(
        string? text, ProductStatus? status, PageRequest page, CancellationToken cancellationToken = default);
}
