namespace ShopStock.Repositories.Entities.Enums;

/// <summary>Why a refresh token stopped working. Stored as rotated, signed_out, …</summary>
public enum RefreshTokenRevokedReason
{
    /// <summary>Used once and replaced by a new token: the normal case.</summary>
    Rotated,
    SignedOut,

    /// <summary>An already rotated token came back, so someone may hold a copy.</summary>
    ReuseDetected,
    UserDeactivated,
    PasswordChanged,
}
