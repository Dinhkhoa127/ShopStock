using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShopStock.Repositories.Data.Conversions;
using ShopStock.Repositories.Entities;
using ShopStock.Repositories.Entities.Enums;

namespace ShopStock.Repositories.Data.Configurations;

internal sealed class WarehouseConfiguration : IEntityTypeConfiguration<Warehouse>
{
    public void Configure(EntityTypeBuilder<Warehouse> builder)
    {
        builder.ToTable(table => table.HasCheckConstraint(
            "ck_warehouses_type", SnakeCaseEnumConverter<WarehouseType>.CheckSql("type")));

        builder.Property(warehouse => warehouse.Code).HasMaxLength(20);
        builder.HasIndex(warehouse => warehouse.Code).IsUnique().HasDatabaseName(UniqueIndexes.WarehouseCode);

        builder.Property(warehouse => warehouse.Name).HasMaxLength(100);

        builder.Property(warehouse => warehouse.Type)
            .HasConversion(new SnakeCaseEnumConverter<WarehouseType>())
            .HasMaxLength(20);
    }
}
