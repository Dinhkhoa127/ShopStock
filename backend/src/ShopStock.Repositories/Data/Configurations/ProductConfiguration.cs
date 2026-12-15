using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShopStock.Repositories.Data.Conversions;
using ShopStock.Repositories.Entities;
using ShopStock.Repositories.Entities.Enums;

namespace ShopStock.Repositories.Data.Configurations;

internal sealed class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    // "Trigram": text cut into pieces of three letters, so PostgreSQL can find a word in the middle of a name.
    private const string Trigram = "gin_trgm_ops";

    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable(table =>
        {
            table.HasCheckConstraint("ck_products_status", SnakeCaseEnumConverter<ProductStatus>.CheckSql("status"));
            table.HasCheckConstraint("ck_products_selling_price", "selling_price >= 0");
            table.HasCheckConstraint("ck_products_weight_grams", "weight_grams >= 0");
            table.HasCheckConstraint("ck_products_low_stock_threshold", "low_stock_threshold >= 0");
        });

        builder.Property(product => product.Sku).HasMaxLength(50);
        builder.HasIndex(product => product.Sku).IsUnique().HasDatabaseName(UniqueIndexes.ProductSku);

        // PostgreSQL treats every NULL as different, so any number of products can have no barcode.
        builder.Property(product => product.Barcode).HasMaxLength(50);
        builder.HasIndex(product => product.Barcode).IsUnique().HasDatabaseName(UniqueIndexes.ProductBarcode);

        builder.Property(product => product.Name).HasMaxLength(200);
        builder.Property(product => product.Unit).HasMaxLength(20);
        builder.Property(product => product.SellingPrice).HasPrecision(18, 0);
        builder.Property(product => product.Status)
            .HasConversion(new SnakeCaseEnumConverter<ProductStatus>())
            .HasMaxLength(20);

        // Serves the search box (FR-PRD-02). All three columns must be in it: the search asks for name OR SKU OR
        // barcode, and one column without an index would force PostgreSQL to read the whole table anyway.
        builder.HasIndex(product => new { product.Name, product.Sku, product.Barcode })
            .HasMethod("gin")
            .HasOperators(Trigram, Trigram, Trigram)
            .HasDatabaseName("ix_products_search");
    }
}
