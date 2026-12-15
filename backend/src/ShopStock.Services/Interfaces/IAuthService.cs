using ShopStock.Services.DTOs.Auth;

namespace ShopStock.Services.Interfaces;

public interface IAuthService
{
    /// <summary>Checks email and password and starts a session (UC-01).</summary>
    Task<Session> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default);

    /// <summary>Trades a refresh token for a new pair of tokens. The old one stops working (FR-AUTH-02).</summary>
    Task<Session> RefreshAsync(string? refreshToken, CancellationToken cancellationToken = default);

    /// <summary>Ends the session the token belongs to. Does nothing if it is unknown or not this user's.</summary>
    Task LogoutAsync(long userId, string? refreshToken, CancellationToken cancellationToken = default);
}
