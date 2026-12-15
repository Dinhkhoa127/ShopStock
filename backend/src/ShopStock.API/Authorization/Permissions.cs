using ShopStock.Repositories.Entities.Enums;

namespace ShopStock.API.Authorization;

/// <summary>
/// The permission matrix (requirements/02 §15) as authorization policies. Endpoints name what they need,
/// e.g. <c>[Authorize(Policy = Permissions.ManageWarehouses)]</c>; only this file knows which roles have it.
/// A row is added together with the first endpoint that uses it.
/// </summary>
public static class Permissions
{
    public const string ViewProductsAndStock = "products_and_stock.view";
    public const string ManageProducts = "products.manage";
    public const string SetSellingPrices = "selling_prices.set";
    public const string ViewSuppliers = "suppliers.view";
    public const string ManageSuppliers = "suppliers.manage";
    public const string ManageWarehouses = "warehouses.manage";

    public static IReadOnlyDictionary<string, UserRole[]> AllowedRoles { get; } = new Dictionary<string, UserRole[]>
    {
        [ViewProductsAndStock] = [UserRole.Owner, UserRole.Warehouse, UserRole.Sales],
        [ManageProducts] = [UserRole.Owner, UserRole.Warehouse],
        [SetSellingPrices] = [UserRole.Owner],
        [ViewSuppliers] = [UserRole.Owner, UserRole.Warehouse],
        [ManageSuppliers] = [UserRole.Owner],
        [ManageWarehouses] = [UserRole.Owner],
    };
}
