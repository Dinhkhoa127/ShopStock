using ShopStock.Repositories.Entities.Enums;

namespace ShopStock.Repositories.Entities;

/// <summary>Table <c>refresh_tokens</c> (database/data-dictionary.md §2). Works once, then is replaced.</summary>
public class RefreshToken : BaseEntity
{
    public long UserId { get; set; }

    public User? User { get; set; }

    /// <summary>SHA-256 of the token. The token itself is never stored, so a leaked database cannot sign anyone in.</summary>
    public string TokenHash { get; set; } = string.Empty;

    /// <summary>Shared by every token that descends from one sign-in, so the whole session can be revoked at once.</summary>
    public Guid FamilyId { get; set; }

    public ClientType Client { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime ExpiresAt { get; set; }

    public DateTime? RevokedAt { get; set; }

    public RefreshTokenRevokedReason? RevokedReason { get; set; }

    public long? ReplacedById { get; set; }

    public RefreshToken? ReplacedBy { get; set; }
}
