using ShopStock.Repositories.Entities.Enums;

namespace ShopStock.Repositories.Entities;

/// <summary>Table <c>warehouses</c> (database/data-dictionary.md §3).</summary>
public class Warehouse : BaseEntity
{
    public string Code { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public WarehouseType Type { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; }
}
