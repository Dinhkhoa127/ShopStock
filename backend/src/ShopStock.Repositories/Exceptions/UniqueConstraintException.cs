namespace ShopStock.Repositories.Exceptions;

/// <summary>
/// The database refused a write because a unique index already has that value.
/// Raised by <see cref="Interfaces.IUnitOfWork.SaveChangesAsync"/> so upper layers never see Npgsql types.
/// </summary>
public sealed class UniqueConstraintException(string? constraintName, Exception innerException)
    : Exception($"Unique constraint '{constraintName}' was violated.", innerException)
{
    public string? ConstraintName { get; } = constraintName;
}
