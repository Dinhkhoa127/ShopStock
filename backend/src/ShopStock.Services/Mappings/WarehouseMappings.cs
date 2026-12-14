using ShopStock.Repositories.Entities;
using ShopStock.Services.DTOs.Warehouses;

namespace ShopStock.Services.Mappings;

// Hand-written mapping: short, checked by the compiler, and the place where cost fields are
// deliberately left out for roles that must not see them (NFR-SEC-05).
internal static class WarehouseMappings
{
    public static WarehouseDto ToDto(this Warehouse warehouse) =>
        new(warehouse.Id, warehouse.Code, warehouse.Name, warehouse.Type, warehouse.IsActive);
}
