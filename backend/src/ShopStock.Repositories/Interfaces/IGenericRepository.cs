using System.Linq.Expressions;
using ShopStock.Repositories.Common;
using ShopStock.Repositories.Entities;

namespace ShopStock.Repositories.Interfaces;

/// <summary>
/// Data access every table with an <c>Id</c> needs. Table-specific queries go in that table's own repository.
/// Changes are written only when <see cref="IUnitOfWork.SaveChangesAsync"/> is called.
/// </summary>
public interface IGenericRepository<TEntity>
    where TEntity : BaseEntity
{
    /// <summary>Loads one row, tracked, so changes to it are saved by the unit of work.</summary>
    Task<TEntity?> GetByIdAsync(long id, CancellationToken cancellationToken = default);

    Task<bool> AnyAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken = default);

    /// <summary>
    /// Reads one page, untracked. Lists are always paged (NFR-PERF-01). Without an order, rows come by <c>Id</c>.
    /// </summary>
    Task<PagedResult<TEntity>> GetPagedAsync(
        PageRequest page,
        Expression<Func<TEntity, bool>>? filter = null,
        Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>>? orderBy = null,
        CancellationToken cancellationToken = default);

    Task AddAsync(TEntity entity, CancellationToken cancellationToken = default);

    void Update(TEntity entity);

    void Remove(TEntity entity);
}
