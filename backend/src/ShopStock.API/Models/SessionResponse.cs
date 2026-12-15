using System.Text.Json.Serialization;
using ShopStock.Services.DTOs.Auth;

namespace ShopStock.API.Models;

/// <summary>Answer to sign-in and refresh. Not a record, so the tokens cannot be printed into a log (NFR-SEC-12).</summary>
public sealed class SessionResponse
{
    public required SignedInUserDto User { get; init; }

    public required string AccessToken { get; init; }

    public required DateTime AccessTokenExpiresAt { get; init; }

    /// <summary>Mobile only. The web app gets it as an httpOnly cookie instead.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? RefreshToken { get; init; }
}
