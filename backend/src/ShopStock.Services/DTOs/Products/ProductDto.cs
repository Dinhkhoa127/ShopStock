using ShopStock.Repositories.Entities.Enums;

namespace ShopStock.Services.DTOs.Products;

/// <summary>What every role may see of a product. Cost is not here on purpose (NFR-SEC-05).</summary>
/// <param name="SellingPrice">Null when the Owner has not set a price yet.</param>
public sealed record ProductDto(
    long Id,
    string Sku,
    string Name,
    string? Barcode,
    string Unit,
    decimal? SellingPrice,
    int? WeightGrams,
    int LowStockThreshold,
    ProductStatus Status,
    DateTime CreatedAt,
    DateTime UpdatedAt);
