using Microsoft.EntityFrameworkCore;
using ShopStock.Repositories.Common;
using ShopStock.Repositories.Data;
using ShopStock.Repositories.Entities;
using ShopStock.Repositories.Interfaces;

namespace ShopStock.Repositories.Implementations;

public sealed class SupplierRepository(ShopStockDbContext context)
    : GenericRepository<Supplier>(context), ISupplierRepository
{
    public Task<PagedResult<Supplier>> SearchAsync(
        string? text, bool? isActive, PageRequest page, CancellationToken cancellationToken = default)
    {
        var pattern = LikePattern.Contains(text);

        return GetPagedAsync(
            page,
            filter: supplier =>
                (isActive == null || supplier.IsActive == isActive)
                && (pattern == null || EF.Functions.ILike(supplier.Name, pattern, LikePattern.EscapeCharacter)),
            orderBy: query => query.OrderBy(supplier => supplier.Name).ThenBy(supplier => supplier.Id),
            cancellationToken);
    }
}
