using System.ComponentModel.DataAnnotations;
using ShopStock.Repositories.Entities.Enums;

namespace ShopStock.Services.DTOs.Warehouses;

/// <summary>Body of <c>POST /api/warehouses</c> (FR-WH-01). Checked automatically by [ApiController] (NFR-SEC-06).</summary>
public sealed record CreateWarehouseRequest
{
    [Required(ErrorMessage = "Vui lòng nhập mã kho.")]
    [StringLength(20, ErrorMessage = "Mã kho tối đa 20 ký tự.")]
    // Spaces around the code are allowed: the service trims them (pasted codes often carry them).
    [RegularExpression(@"^\s*[A-Za-z0-9_-]+\s*$", ErrorMessage = "Mã kho chỉ gồm chữ không dấu, số, '-' và '_'.")]
    public string Code { get; init; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập tên kho.")]
    [StringLength(100, ErrorMessage = "Tên kho tối đa 100 ký tự.")]
    public string Name { get; init; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng chọn loại kho.")]
    [EnumDataType(typeof(WarehouseType), ErrorMessage = "Loại kho không hợp lệ.")]
    public WarehouseType? Type { get; init; }
}
