using ShopStock.Repositories.Common;
using ShopStock.Repositories.Entities;
using ShopStock.Repositories.Exceptions;
using ShopStock.Repositories.Interfaces;
using ShopStock.Services.DTOs.Warehouses;
using ShopStock.Services.Exceptions;
using ShopStock.Services.Interfaces;
using ShopStock.Services.Mappings;

namespace ShopStock.Services.Implementations;

public sealed class WarehouseService(IUnitOfWork unitOfWork, TimeProvider clock) : IWarehouseService
{
    public async Task<PagedResult<WarehouseDto>> GetPagedAsync(PageRequest page, CancellationToken cancellationToken = default)
    {
        var warehouses = await unitOfWork.Warehouses.GetPagedAsync(
            page,
            orderBy: query => query.OrderBy(warehouse => warehouse.Code),
            cancellationToken: cancellationToken);

        return warehouses.Map(warehouse => warehouse.ToDto());
    }

    public async Task<WarehouseDto> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        var warehouse = await unitOfWork.Warehouses.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException("warehouse.not_found", $"Không tìm thấy kho có mã số {id}.");

        return warehouse.ToDto();
    }

    public async Task<WarehouseDto> CreateAsync(CreateWarehouseRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        var code = request.Code.Trim().ToUpperInvariant();

        // Checked first for a friendly message; the unique index below still guards against two requests at once.
        if (await unitOfWork.Warehouses.CodeExistsAsync(code, cancellationToken))
        {
            throw CodeTaken(code);
        }

        var warehouse = new Warehouse
        {
            Code = code,
            Name = request.Name.Trim(),
            Type = request.Type ?? throw new ArgumentException("Type is required.", nameof(request)),
            CreatedAt = clock.GetUtcNow().UtcDateTime,
        };

        await unitOfWork.Warehouses.AddAsync(warehouse, cancellationToken);
        try
        {
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }
        catch (UniqueConstraintException)
        {
            throw CodeTaken(code);
        }

        return warehouse.ToDto();
    }

    private static ConflictException CodeTaken(string code) =>
        new("warehouse.code_taken", $"Mã kho {code} đã tồn tại.");
}
