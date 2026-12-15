using ShopStock.Repositories.Entities;
using ShopStock.Repositories.Entities.Enums;

namespace ShopStock.Repositories.Interfaces;

public interface IRefreshTokenRepository : IGenericRepository<RefreshToken>
{
    /// <summary>
    /// Finds a token and locks its row until the transaction ends, so two requests with the same token
    /// are handled one after the other. Call inside <see cref="IUnitOfWork.ExecuteInTransactionAsync"/>.
    /// </summary>
    Task<RefreshToken?> FindByHashForUpdateAsync(string tokenHash, CancellationToken cancellationToken = default);

    /// <summary>Revokes every active token of one sign-in. Writes at once, without <c>SaveChangesAsync</c>.</summary>
    Task RevokeFamilyAsync(
        Guid familyId, RefreshTokenRevokedReason reason, DateTime revokedAt, CancellationToken cancellationToken = default);

    /// <summary>Revokes every active token of one user, on all devices. Writes at once.</summary>
    Task RevokeAllOfUserAsync(
        long userId, RefreshTokenRevokedReason reason, DateTime revokedAt, CancellationToken cancellationToken = default);
}
