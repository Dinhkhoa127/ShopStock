using ShopStock.Repositories.Entities;
using ShopStock.Services.DTOs.Suppliers;

namespace ShopStock.Services.Mappings;

internal static class SupplierMappings
{
    public static SupplierDto ToDto(this Supplier supplier) => new(
        supplier.Id,
        supplier.Name,
        supplier.ContactName,
        supplier.Phone,
        supplier.Email,
        supplier.Note,
        supplier.IsActive,
        supplier.CreatedAt,
        supplier.UpdatedAt);

    /// <summary>Copies what the user sent onto the entity, cleaned up. Used by both create and update.</summary>
    public static void Apply(this Supplier supplier, SupplierFields fields)
    {
        supplier.Name = fields.Name.Trim();
        supplier.ContactName = fields.ContactName.TrimToNull();
        supplier.Phone = fields.Phone.TrimToNull();
        supplier.Email = fields.Email.TrimToNull();
        supplier.Note = fields.Note.TrimToNull();
    }
}
