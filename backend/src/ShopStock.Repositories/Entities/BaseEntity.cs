namespace ShopStock.Repositories.Entities;

/// <summary>
/// Base for every table with a single <c>bigint</c> identity key (ADR-0003).
/// Tables with a composite key, such as <c>stock_levels</c>, do not inherit it.
/// </summary>
public abstract class BaseEntity
{
    public long Id { get; set; }
}
