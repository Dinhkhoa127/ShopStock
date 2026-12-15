namespace ShopStock.Repositories.Interfaces;

/// <summary>
/// One business operation = one unit of work. Every repository here shares the same DbContext,
/// so their changes are saved together, or not at all.
/// </summary>
public interface IUnitOfWork
{
    IProductRepository Products { get; }

    IRefreshTokenRepository RefreshTokens { get; }

    ISupplierRepository Suppliers { get; }

    IWarehouseRepository Warehouses { get; }

    /// <summary>Writes all pending changes in one database transaction.</summary>
    /// <exception cref="Exceptions.UniqueConstraintException">A unique index refused a value.</exception>
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Runs <paramref name="operation"/> inside an explicit transaction, saves and commits.
    /// Needed when the operation must read under a row lock first (confirm, ship: ADR-0001).
    /// If the operation throws, everything is rolled back.
    /// </summary>
    Task<T> ExecuteInTransactionAsync<T>(Func<CancellationToken, Task<T>> operation, CancellationToken cancellationToken = default);
}
