using ShopStock.Repositories.Entities.Enums;

namespace ShopStock.Repositories.Entities;

/// <summary>Table <c>products</c> (database/data-dictionary.md §3). Holds no cost: that lives in the cost layers.</summary>
public class Product : BaseEntity
{
    public string Sku { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string? Barcode { get; set; }

    public string Unit { get; set; } = string.Empty;

    /// <summary>
    /// Whole VND. The default price for new order lines; an order keeps the price it was sold at.
    /// Null until the Owner sets it: warehouse staff may add a product but not price it.
    /// </summary>
    public decimal? SellingPrice { get; set; }

    public int? WeightGrams { get; set; }

    public int LowStockThreshold { get; set; }

    public ProductStatus Status { get; set; } = ProductStatus.Active;

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }
}
