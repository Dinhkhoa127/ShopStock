using System.ComponentModel.DataAnnotations;

namespace ShopStock.Services.DTOs.Suppliers;

/// <summary>The fields that creating and editing a supplier have in common (FR-PUR-01).</summary>
public abstract record SupplierFields
{
    [Required(ErrorMessage = "Vui lòng nhập tên nhà cung cấp.")]
    [StringLength(200, ErrorMessage = "Tên nhà cung cấp tối đa 200 ký tự.")]
    public string Name { get; init; } = string.Empty;

    [StringLength(100, ErrorMessage = "Tên người liên hệ tối đa 100 ký tự.")]
    public string? ContactName { get; init; }

    [StringLength(20, ErrorMessage = "Số điện thoại tối đa 20 ký tự.")]
    [RegularExpression(@"^[0-9+(). -]*$", ErrorMessage = "Số điện thoại chỉ gồm số và các dấu + ( ) . -")]
    public string? Phone { get; init; }

    [StringLength(254, ErrorMessage = "Email tối đa 254 ký tự.")]
    [EmailAddress(ErrorMessage = "Email không hợp lệ.")]
    public string? Email { get; init; }

    [StringLength(1000, ErrorMessage = "Ghi chú tối đa 1000 ký tự.")]
    public string? Note { get; init; }
}

/// <summary>Body of <c>POST /api/suppliers</c>. A new supplier is always active.</summary>
public sealed record CreateSupplierRequest : SupplierFields;

/// <summary>Body of <c>PUT /api/suppliers/{id}</c>. Replaces every field, so send the whole supplier.</summary>
public sealed record UpdateSupplierRequest : SupplierFields
{
    // Nullable although required: a plain bool would read a forgotten field as false and switch the supplier off.
    [Required(ErrorMessage = "Vui lòng cho biết nhà cung cấp còn giao dịch không.")]
    public bool? IsActive { get; init; }
}
