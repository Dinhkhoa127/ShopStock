using ShopStock.Repositories.Entities;
using ShopStock.Services.DTOs.Products;

namespace ShopStock.Services.Mappings;

internal static class ProductMappings
{
    public static ProductDto ToDto(this Product product) => new(
        product.Id,
        product.Sku,
        product.Name,
        product.Barcode,
        product.Unit,
        product.SellingPrice,
        product.WeightGrams,
        product.LowStockThreshold,
        product.Status,
        product.CreatedAt,
        product.UpdatedAt);

    /// <summary>Copies what the user sent onto the entity, cleaned up. Used by both create and update. Leaves the price alone.</summary>
    public static void Apply(this Product product, ProductFields fields)
    {
        product.Sku = fields.Sku.ToCode();
        product.Name = fields.Name.Trim();
        product.Barcode = fields.Barcode.TrimToNull();
        product.Unit = fields.Unit.Trim();
        product.WeightGrams = fields.WeightGrams;
        product.LowStockThreshold = fields.LowStockThreshold;
    }
}
