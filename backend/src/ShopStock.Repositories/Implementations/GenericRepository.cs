using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using ShopStock.Repositories.Common;
using ShopStock.Repositories.Data;
using ShopStock.Repositories.Entities;
using ShopStock.Repositories.Interfaces;

namespace ShopStock.Repositories.Implementations;

public class GenericRepository<TEntity>(ShopStockDbContext context) : IGenericRepository<TEntity>
    where TEntity : BaseEntity
{
    protected ShopStockDbContext Context { get; } = context;

    protected DbSet<TEntity> DbSet => Context.Set<TEntity>();

    public Task<TEntity?> GetByIdAsync(long id, CancellationToken cancellationToken = default) =>
        DbSet.FirstOrDefaultAsync(entity => entity.Id == id, cancellationToken);

    public Task<bool> AnyAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken = default) =>
        DbSet.AnyAsync(predicate, cancellationToken);

    public async Task<PagedResult<TEntity>> GetPagedAsync(
        PageRequest page,
        Expression<Func<TEntity, bool>>? filter = null,
        Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>>? orderBy = null,
        CancellationToken cancellationToken = default)
    {
        IQueryable<TEntity> query = DbSet.AsNoTracking();
        if (filter is not null)
        {
            query = query.Where(filter);
        }

        var totalCount = await query.CountAsync(cancellationToken);

        // A stable order is required, or the same row could appear on two pages.
        var ordered = orderBy?.Invoke(query) ?? query.OrderBy(entity => entity.Id);
        var items = await ordered.Skip(page.Skip).Take(page.Size).ToListAsync(cancellationToken);

        return new PagedResult<TEntity>(items, page.Page, page.Size, totalCount);
    }

    public async Task AddAsync(TEntity entity, CancellationToken cancellationToken = default) =>
        await DbSet.AddAsync(entity, cancellationToken);

    public void Update(TEntity entity) => DbSet.Update(entity);

    public void Remove(TEntity entity) => DbSet.Remove(entity);
}
