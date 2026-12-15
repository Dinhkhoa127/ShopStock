using Microsoft.EntityFrameworkCore;
using ShopStock.Repositories.Data;
using ShopStock.Repositories.Entities;
using ShopStock.Repositories.Entities.Enums;
using ShopStock.Repositories.Interfaces;

namespace ShopStock.Repositories.Implementations;

public sealed class RefreshTokenRepository(ShopStockDbContext context)
    : GenericRepository<RefreshToken>(context), IRefreshTokenRepository
{
    public async Task<RefreshToken?> FindByHashForUpdateAsync(string tokenHash, CancellationToken cancellationToken = default)
    {
        // FromSql turns {tokenHash} into a SQL parameter; it is not string concatenation.
        var found = await DbSet
            .FromSql($"SELECT * FROM refresh_tokens WHERE token_hash = {tokenHash} FOR UPDATE")
            .ToListAsync(cancellationToken);

        return found.SingleOrDefault();
    }

    public Task RevokeFamilyAsync(
        Guid familyId, RefreshTokenRevokedReason reason, DateTime revokedAt, CancellationToken cancellationToken = default) =>
        RevokeAsync(DbSet.Where(token => token.FamilyId == familyId), reason, revokedAt, cancellationToken);

    public Task RevokeAllOfUserAsync(
        long userId, RefreshTokenRevokedReason reason, DateTime revokedAt, CancellationToken cancellationToken = default) =>
        RevokeAsync(DbSet.Where(token => token.UserId == userId), reason, revokedAt, cancellationToken);

    // Tokens that are already revoked keep their first reason.
    private static Task<int> RevokeAsync(
        IQueryable<RefreshToken> tokens, RefreshTokenRevokedReason reason, DateTime revokedAt, CancellationToken cancellationToken) =>
        tokens
            .Where(token => token.RevokedAt == null)
            .ExecuteUpdateAsync(
                update => update
                    .SetProperty(token => token.RevokedAt, revokedAt)
                    .SetProperty(token => token.RevokedReason, reason),
                cancellationToken);
}
