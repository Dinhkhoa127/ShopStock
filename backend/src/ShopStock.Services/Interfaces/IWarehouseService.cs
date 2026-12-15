using ShopStock.Repositories.Common;
using ShopStock.Services.DTOs.Warehouses;

namespace ShopStock.Services.Interfaces;

public interface IWarehouseService
{
    Task<PagedResult<WarehouseDto>> GetPagedAsync(PageRequest page, CancellationToken cancellationToken = default);

    /// <exception cref="Exceptions.NotFoundException">No warehouse with that ID.</exception>
    Task<WarehouseDto> GetByIdAsync(long id, CancellationToken cancellationToken = default);

    /// <exception cref="Exceptions.ConflictException">The code is already used.</exception>
    Task<WarehouseDto> CreateAsync(CreateWarehouseRequest request, CancellationToken cancellationToken = default);

    Task<WarehouseDto> UpdateAsync(long id, UpdateWarehouseRequest request, CancellationToken cancellationToken = default);
}
