using ShopStock.Repositories.Entities.Enums;

namespace ShopStock.Services.DTOs.Auth;

/// <summary>
/// A new pair of tokens, handed to the controller, which decides how the refresh token travels.
/// Not a record, so that the tokens cannot be printed into a log by accident (NFR-SEC-12).
/// </summary>
public sealed class Session
{
    public required SignedInUserDto User { get; init; }

    public required ClientType Client { get; init; }

    public required string AccessToken { get; init; }

    public required DateTime AccessTokenExpiresAt { get; init; }

    public required string RefreshToken { get; init; }

    public required DateTime RefreshTokenExpiresAt { get; init; }
}
