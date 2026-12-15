using ShopStock.Repositories.Common;
using ShopStock.Repositories.Entities;
using ShopStock.Repositories.Interfaces;
using ShopStock.Services.DTOs.Suppliers;
using ShopStock.Services.Exceptions;
using ShopStock.Services.Interfaces;
using ShopStock.Services.Mappings;

namespace ShopStock.Services.Implementations;

/// <summary>Suppliers (FR-PUR-01). Two suppliers may share a name, so nothing here has to be unique.</summary>
public sealed class SupplierService(IUnitOfWork unitOfWork, TimeProvider clock) : ISupplierService
{
    public async Task<PagedResult<SupplierDto>> SearchAsync(
        string? text, bool? isActive, PageRequest page, CancellationToken cancellationToken = default)
    {
        var suppliers = await unitOfWork.Suppliers.SearchAsync(text, isActive, page, cancellationToken);
        return suppliers.Map(supplier => supplier.ToDto());
    }

    public async Task<SupplierDto> GetByIdAsync(long id, CancellationToken cancellationToken = default) =>
        (await FindAsync(id, cancellationToken)).ToDto();

    public async Task<SupplierDto> CreateAsync(CreateSupplierRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        var now = clock.GetUtcNow().UtcDateTime;

        var supplier = new Supplier { CreatedAt = now, UpdatedAt = now };
        supplier.Apply(request);

        await unitOfWork.Suppliers.AddAsync(supplier, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return supplier.ToDto();
    }

    public async Task<SupplierDto> UpdateAsync(long id, UpdateSupplierRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        var supplier = await FindAsync(id, cancellationToken);

        supplier.Apply(request);
        supplier.IsActive = request.IsActive ?? throw new ArgumentException("IsActive is required.", nameof(request));
        supplier.UpdatedAt = clock.GetUtcNow().UtcDateTime;

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return supplier.ToDto();
    }

    private async Task<Supplier> FindAsync(long id, CancellationToken cancellationToken) =>
        await unitOfWork.Suppliers.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException("supplier.not_found", $"Không tìm thấy nhà cung cấp có mã số {id}.");
}
