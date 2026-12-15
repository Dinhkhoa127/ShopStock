using ShopStock.Repositories.Common;
using ShopStock.Services.DTOs.Suppliers;

namespace ShopStock.Services.Interfaces;

public interface ISupplierService
{
    Task<PagedResult<SupplierDto>> SearchAsync(
        string? text, bool? isActive, PageRequest page, CancellationToken cancellationToken = default);

    Task<SupplierDto> GetByIdAsync(long id, CancellationToken cancellationToken = default);

    Task<SupplierDto> CreateAsync(CreateSupplierRequest request, CancellationToken cancellationToken = default);

    Task<SupplierDto> UpdateAsync(long id, UpdateSupplierRequest request, CancellationToken cancellationToken = default);
}
