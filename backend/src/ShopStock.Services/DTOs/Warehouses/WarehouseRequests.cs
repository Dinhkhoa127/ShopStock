using System.ComponentModel.DataAnnotations;
using ShopStock.Repositories.Entities.Enums;

namespace ShopStock.Services.DTOs.Warehouses;

/// <summary>The fields that creating and editing a warehouse have in common (FR-WH-01).</summary>
public abstract record WarehouseFields
{
    [Required(ErrorMessage = "Vui lòng nhập mã kho.")]
    [StringLength(20, ErrorMessage = "Mã kho tối đa 20 ký tự.")]
    // Spaces around the code are allowed: the service trims them (pasted codes often carry them).
    [RegularExpression(@"^\s*[A-Za-z0-9_-]+\s*$", ErrorMessage = "Mã kho chỉ gồm chữ không dấu, số, '-' và '_'.")]
    public string Code { get; init; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập tên kho.")]
    [StringLength(100, ErrorMessage = "Tên kho tối đa 100 ký tự.")]
    public string Name { get; init; } = string.Empty;
}

/// <summary>Body of <c>POST /api/warehouses</c>.</summary>
public sealed record CreateWarehouseRequest : WarehouseFields
{
    [Required(ErrorMessage = "Vui lòng chọn loại kho.")]
    [EnumDataType(typeof(WarehouseType), ErrorMessage = "Loại kho không hợp lệ.")]
    public WarehouseType? Type { get; init; }
}

/// <summary>
/// Body of <c>PUT /api/warehouses/{id}</c>. The type cannot be changed: broken goods in a "damaged" warehouse
/// would become sellable with one click (RULE-02).
/// </summary>
public sealed record UpdateWarehouseRequest : WarehouseFields
{
    [Required(ErrorMessage = "Vui lòng cho biết kho còn dùng không.")]
    public bool? IsActive { get; init; }
}
