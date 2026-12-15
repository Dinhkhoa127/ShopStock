using Microsoft.EntityFrameworkCore;
using Npgsql;
using ShopStock.Repositories.Data;
using ShopStock.Repositories.Exceptions;
using ShopStock.Repositories.Interfaces;

namespace ShopStock.Repositories.Implementations;

public sealed class UnitOfWork(ShopStockDbContext context) : IUnitOfWork
{
    private IProductRepository? _products;
    private IRefreshTokenRepository? _refreshTokens;
    private ISupplierRepository? _suppliers;
    private IWarehouseRepository? _warehouses;

    // Repositories are created on first use and all share this request's DbContext.
    public IProductRepository Products => _products ??= new ProductRepository(context);

    public IRefreshTokenRepository RefreshTokens => _refreshTokens ??= new RefreshTokenRepository(context);

    public ISupplierRepository Suppliers => _suppliers ??= new SupplierRepository(context);

    public IWarehouseRepository Warehouses => _warehouses ??= new WarehouseRepository(context);

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            return await context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception) when (exception.InnerException is PostgresException
        {
            SqlState: PostgresErrorCodes.UniqueViolation,
        } postgres)
        {
            throw new UniqueConstraintException(postgres.ConstraintName, exception);
        }
    }

    public async Task<T> ExecuteInTransactionAsync<T>(
        Func<CancellationToken, Task<T>> operation,
        CancellationToken cancellationToken = default)
    {
        // The execution strategy keeps this correct if connection retries are switched on later:
        // a retry then re-runs the whole transaction, not half of it.
        var strategy = context.Database.CreateExecutionStrategy();
        return await strategy.ExecuteAsync(async () =>
        {
            await using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);
            var result = await operation(cancellationToken);
            await SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return result;
        });
    }
}
