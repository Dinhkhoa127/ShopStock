using ShopStock.Repositories.Common;
using ShopStock.Repositories.Data;
using ShopStock.Repositories.Entities;
using ShopStock.Repositories.Entities.Enums;
using ShopStock.Repositories.Exceptions;
using ShopStock.Repositories.Interfaces;
using ShopStock.Services.DTOs.Products;
using ShopStock.Services.Exceptions;
using ShopStock.Services.Interfaces;
using ShopStock.Services.Mappings;

namespace ShopStock.Services.Implementations;

/// <summary>Products (FR-PRD-01, FR-PRD-02, FR-PRD-04). There is no delete: a product is set inactive instead.</summary>
public sealed class ProductService(IUnitOfWork unitOfWork, TimeProvider clock) : IProductService
{
    public async Task<PagedResult<ProductDto>> SearchAsync(
        string? text, ProductStatus? status, PageRequest page, CancellationToken cancellationToken = default)
    {
        var products = await unitOfWork.Products.SearchAsync(text, status, page, cancellationToken);
        return products.Map(product => product.ToDto());
    }

    public async Task<ProductDto> GetByIdAsync(long id, CancellationToken cancellationToken = default) =>
        (await FindAsync(id, cancellationToken)).ToDto();

    public async Task<ProductDto> CreateAsync(CreateProductRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        var now = clock.GetUtcNow().UtcDateTime;

        var product = new Product { CreatedAt = now, UpdatedAt = now };
        product.Apply(request);

        await unitOfWork.Products.AddAsync(product, cancellationToken);
        await SaveAsync(product, cancellationToken);
        return product.ToDto();
    }

    public async Task<ProductDto> UpdateAsync(long id, UpdateProductRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        var product = await FindAsync(id, cancellationToken);

        product.Apply(request);
        product.Status = request.Status ?? throw new ArgumentException("Status is required.", nameof(request));
        product.UpdatedAt = clock.GetUtcNow().UtcDateTime;

        // No Update() call: EF Core watches the entity it loaded and writes only the columns that changed.
        await SaveAsync(product, cancellationToken);
        return product.ToDto();
    }

    public async Task<ProductDto> SetSellingPriceAsync(
        long id, SetSellingPriceRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        var product = await FindAsync(id, cancellationToken);

        product.SellingPrice = request.SellingPrice ?? throw new ArgumentException("SellingPrice is required.", nameof(request));
        product.UpdatedAt = clock.GetUtcNow().UtcDateTime;

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return product.ToDto();
    }

    private async Task<Product> FindAsync(long id, CancellationToken cancellationToken) =>
        await unitOfWork.Products.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException("product.not_found", $"Không tìm thấy sản phẩm có mã số {id}.");

    // The unique indexes decide, not a "does it exist?" query before saving: between that query and the save,
    // someone else could take the same SKU.
    private async Task SaveAsync(Product product, CancellationToken cancellationToken)
    {
        try
        {
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }
        catch (UniqueConstraintException exception) when (exception.ConstraintName == UniqueIndexes.ProductSku)
        {
            throw new ConflictException("product.sku_taken", $"Mã hàng {product.Sku} đã tồn tại.");
        }
        catch (UniqueConstraintException exception) when (exception.ConstraintName == UniqueIndexes.ProductBarcode)
        {
            throw new ConflictException("product.barcode_taken", $"Mã vạch {product.Barcode} đã thuộc về sản phẩm khác.");
        }
    }
}
