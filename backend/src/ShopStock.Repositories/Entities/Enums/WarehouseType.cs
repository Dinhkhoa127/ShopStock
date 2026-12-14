namespace ShopStock.Repositories.Entities.Enums;

/// <summary>Stored as snake_case text: sellable, return_hold, damaged.</summary>
public enum WarehouseType
{
    /// <summary>Stock here can be sold (RULE-02).</summary>
    Sellable,

    /// <summary>Returned items waiting for QC. Never available for sale.</summary>
    ReturnHold,

    /// <summary>Broken items. Never available for sale.</summary>
    Damaged,
}
