using System.ComponentModel.DataAnnotations;
using ShopStock.Repositories.Entities.Enums;
using ShopStock.Services.DTOs.Validation;

namespace ShopStock.Services.DTOs.Products;

/// <summary>
/// The fields that creating and editing a product have in common (FR-PRD-01). The selling price is not one of them:
/// only the Owner may set it, through <see cref="SetSellingPriceRequest"/>.
/// </summary>
public abstract record ProductFields
{
    [Required(ErrorMessage = "Vui lòng nhập mã hàng.")]
    [StringLength(50, ErrorMessage = "Mã hàng tối đa 50 ký tự.")]
    [RegularExpression(@"^\s*[A-Za-z0-9._/-]+\s*$", ErrorMessage = "Mã hàng chỉ gồm chữ không dấu, số và các dấu . _ / -")]
    public string Sku { get; init; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập tên sản phẩm.")]
    [StringLength(200, ErrorMessage = "Tên sản phẩm tối đa 200 ký tự.")]
    public string Name { get; init; } = string.Empty;

    [StringLength(50, ErrorMessage = "Mã vạch tối đa 50 ký tự.")]
    public string? Barcode { get; init; }

    [Required(ErrorMessage = "Vui lòng nhập đơn vị tính.")]
    [StringLength(20, ErrorMessage = "Đơn vị tính tối đa 20 ký tự.")]
    public string Unit { get; init; } = "cái";

    [Range(0, 1_000_000, ErrorMessage = "Khối lượng phải từ 0 đến {2} gram.")]
    public int? WeightGrams { get; init; }

    [Range(0, 1_000_000, ErrorMessage = "Ngưỡng sắp hết hàng phải từ 0 đến {2}.")]
    public int LowStockThreshold { get; init; }
}

/// <summary>Body of <c>POST /api/products</c>. A new product is always active.</summary>
public sealed record CreateProductRequest : ProductFields;

/// <summary>Body of <c>PUT /api/products/{id}</c>. Replaces every field, so send the whole product.</summary>
public sealed record UpdateProductRequest : ProductFields
{
    /// <summary>Set to inactive instead of deleting (FR-PRD-04).</summary>
    [Required(ErrorMessage = "Vui lòng chọn trạng thái.")]
    [EnumDataType(typeof(ProductStatus), ErrorMessage = "Trạng thái không hợp lệ.")]
    public ProductStatus? Status { get; init; }
}

/// <summary>Body of <c>PUT /api/products/{id}/selling-price</c>.</summary>
public sealed record SetSellingPriceRequest
{
    // Nullable although required: a plain decimal would turn a forgotten price into 0 without any error.
    [Required(ErrorMessage = "Vui lòng nhập giá bán.")]
    [WholeVnd(ErrorMessage = "Giá bán phải là số tiền nguyên, từ 0 đồng trở lên.")]
    public decimal? SellingPrice { get; init; }
}
