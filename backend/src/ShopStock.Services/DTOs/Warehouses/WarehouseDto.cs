using ShopStock.Repositories.Entities.Enums;

namespace ShopStock.Services.DTOs.Warehouses;

/// <summary>What the API returns for a warehouse. Entities never leave the service layer.</summary>
public sealed record WarehouseDto(long Id, string Code, string Name, WarehouseType Type, bool IsActive);
