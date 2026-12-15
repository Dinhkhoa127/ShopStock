using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShopStock.Repositories.Entities;

namespace ShopStock.Repositories.Data.Configurations;

internal sealed class SupplierConfiguration : IEntityTypeConfiguration<Supplier>
{
    public void Configure(EntityTypeBuilder<Supplier> builder)
    {
        builder.Property(supplier => supplier.Name).HasMaxLength(200);
        builder.Property(supplier => supplier.ContactName).HasMaxLength(100);
        builder.Property(supplier => supplier.Phone).HasMaxLength(20);
        builder.Property(supplier => supplier.Email).HasMaxLength(254);
        builder.Property(supplier => supplier.Note).HasMaxLength(1000);
    }
}
