namespace ShopStock.Repositories.Data;

/// <summary>
/// Names of the unique indexes that a user can run into. The mapping creates the index with this name, and a service
/// compares it with <see cref="Exceptions.UniqueConstraintException.ConstraintName"/> to say which value was taken.
/// </summary>
public static class UniqueIndexes
{
    public const string ProductSku = "ix_products_sku";
    public const string ProductBarcode = "ix_products_barcode";
    public const string WarehouseCode = "ix_warehouses_code";
}
