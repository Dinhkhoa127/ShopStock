namespace ShopStock.Services.Security;

/// <summary>How long a session and its tokens live (NFR-SEC-02).</summary>
public static class SessionLifetimes
{
    /// <summary>Short, because an access token cannot be taken back: it works until it expires.</summary>
    public static readonly TimeSpan AccessToken = TimeSpan.FromMinutes(15);

    /// <summary>Counted again from every refresh, so people are signed out after 7 days without use.</summary>
    public static readonly TimeSpan RefreshToken = TimeSpan.FromDays(7);

    /// <summary>
    /// Two browser tabs can send the same token at almost the same moment. Within this time the second one is
    /// refused but not treated as theft, so the user is not signed out for it.
    /// </summary>
    public static readonly TimeSpan ReuseGrace = TimeSpan.FromSeconds(10);
}
