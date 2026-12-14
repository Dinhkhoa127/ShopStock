namespace ShopStock.Repositories.Entities.Enums;

/// <summary>How a purchase lot's extra costs are split over its lines (RULE-03). Stored as by_value, by_quantity.</summary>
public enum AllocationMethod
{
    ByValue,
    ByQuantity,
}
