namespace ShopStock.Services.DTOs.Suppliers;

public sealed record SupplierDto(
    long Id,
    string Name,
    string? ContactName,
    string? Phone,
    string? Email,
    string? Note,
    bool IsActive,
    DateTime CreatedAt,
    DateTime UpdatedAt);
