using ShopStock.Repositories.Common;
using ShopStock.Repositories.Entities.Enums;
using ShopStock.Services.DTOs.Products;

namespace ShopStock.Services.Interfaces;

public interface IProductService
{
    Task<PagedResult<ProductDto>> SearchAsync(
        string? text, ProductStatus? status, PageRequest page, CancellationToken cancellationToken = default);

    Task<ProductDto> GetByIdAsync(long id, CancellationToken cancellationToken = default);

    Task<ProductDto> CreateAsync(CreateProductRequest request, CancellationToken cancellationToken = default);

    /// <summary>Changes everything except the selling price.</summary>
    Task<ProductDto> UpdateAsync(long id, UpdateProductRequest request, CancellationToken cancellationToken = default);

    Task<ProductDto> SetSellingPriceAsync(long id, SetSellingPriceRequest request, CancellationToken cancellationToken = default);
}
