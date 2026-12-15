namespace ShopStock.Repositories.Entities.Enums;

/// <summary>Products are never deleted, only set inactive (FR-PRD-04). Stored as active, inactive.</summary>
public enum ProductStatus
{
    Active,

    /// <summary>Cannot be added to new orders or lots, but old documents still show it.</summary>
    Inactive,
}
