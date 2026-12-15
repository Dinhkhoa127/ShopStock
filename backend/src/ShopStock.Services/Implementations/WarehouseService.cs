using ShopStock.Repositories.Common;
using ShopStock.Repositories.Data;
using ShopStock.Repositories.Entities;
using ShopStock.Repositories.Exceptions;
using ShopStock.Repositories.Interfaces;
using ShopStock.Services.DTOs.Warehouses;
using ShopStock.Services.Exceptions;
using ShopStock.Services.Interfaces;
using ShopStock.Services.Mappings;

namespace ShopStock.Services.Implementations;

/// <summary>Warehouses (FR-WH-01). At least one active warehouse of each type must always exist.</summary>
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

    public async Task<WarehouseDto> GetByIdAsync(long id, CancellationToken cancellationToken = default) =>
        (await FindAsync(id, cancellationToken)).ToDto();

    public async Task<WarehouseDto> CreateAsync(CreateWarehouseRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var warehouse = new Warehouse
        {
            Code = request.Code.ToCode(),
            Name = request.Name.Trim(),
            Type = request.Type ?? throw new ArgumentException("Type is required.", nameof(request)),
            CreatedAt = clock.GetUtcNow().UtcDateTime,
        };

        try
        {
            await unitOfWork.Warehouses.AddAsync(warehouse, cancellationToken);
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }
        catch (UniqueConstraintException exception) when (exception.ConstraintName == UniqueIndexes.WarehouseCode)
        {
            throw CodeTaken(warehouse.Code);
        }

        return warehouse.ToDto();
    }

    public async Task<WarehouseDto> UpdateAsync(long id, UpdateWarehouseRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        var isActive = request.IsActive ?? throw new ArgumentException("IsActive is required.", nameof(request));
        var code = request.Code.ToCode();

        try
        {
            // A transaction, because the check for the last warehouse and the save must not be separated.
            return await unitOfWork.ExecuteInTransactionAsync(
                async transactionToken =>
                {
                    var warehouse = await FindAsync(id, transactionToken);
                    if (warehouse.IsActive && !isActive)
                    {
                        await EnsureAnotherOfSameTypeAsync(warehouse, transactionToken);
                    }

                    warehouse.Code = code;
                    warehouse.Name = request.Name.Trim();
                    warehouse.IsActive = isActive;
                    return warehouse.ToDto();
                },
                cancellationToken);
        }
        catch (UniqueConstraintException exception) when (exception.ConstraintName == UniqueIndexes.WarehouseCode)
        {
            throw CodeTaken(code);
        }
    }

    private async Task EnsureAnotherOfSameTypeAsync(Warehouse warehouse, CancellationToken cancellationToken)
    {
        var activeIds = await unitOfWork.Warehouses.LockActiveIdsAsync(warehouse.Type, cancellationToken);
        if (activeIds.All(id => id == warehouse.Id))
        {
            throw new BusinessRuleException(
                "warehouse.last_of_type", "Không thể ngừng dùng kho này vì đây là kho cuối cùng thuộc loại của nó.");
        }
    }

    private async Task<Warehouse> FindAsync(long id, CancellationToken cancellationToken) =>
        await unitOfWork.Warehouses.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException("warehouse.not_found", $"Không tìm thấy kho có mã số {id}.");

    private static ConflictException CodeTaken(string code) =>
        new("warehouse.code_taken", $"Mã kho {code} đã tồn tại.");
}
