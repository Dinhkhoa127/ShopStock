namespace ShopStock.Repositories.Entities.Enums;

/// <summary>Where a session lives. It decides how the refresh token travels (NFR-SEC-02). Stored as web, mobile.</summary>
public enum ClientType
{
    /// <summary>Refresh token in an httpOnly cookie that JavaScript cannot read.</summary>
    Web,

    /// <summary>Refresh token in the response body; the app keeps it in the phone's keychain.</summary>
    Mobile,
}
