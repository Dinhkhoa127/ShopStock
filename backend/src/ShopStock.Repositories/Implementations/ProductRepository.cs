using Microsoft.EntityFrameworkCore;
using ShopStock.Repositories.Common;
using ShopStock.Repositories.Data;
using ShopStock.Repositories.Entities;
using ShopStock.Repositories.Entities.Enums;
using ShopStock.Repositories.Interfaces;

namespace ShopStock.Repositories.Implementations;

public sealed class ProductRepository(ShopStockDbContext context)
    : GenericRepository<Product>(context), IProductRepository
{
    public Task<PagedResult<Product>> SearchAsync(
        string? text, ProductStatus? status, PageRequest page, CancellationToken cancellationToken = default)
    {
        var pattern = LikePattern.Contains(text);

        // EF Core leaves a condition out of the SQL when its value is null, so one expression covers every combination.
        return GetPagedAsync(
            page,
            filter: product =>
                (status == null || product.Status == status)
                && (pattern == null
                    || EF.Functions.ILike(product.Name, pattern, LikePattern.EscapeCharacter)
                    || EF.Functions.ILike(product.Sku, pattern, LikePattern.EscapeCharacter)
                    || EF.Functions.ILike(product.Barcode!, pattern, LikePattern.EscapeCharacter)),
            orderBy: query => query.OrderBy(product => product.Name).ThenBy(product => product.Id),
            cancellationToken);
    }
}
