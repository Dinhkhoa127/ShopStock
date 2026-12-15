using System.ComponentModel.DataAnnotations;

namespace ShopStock.Services.DTOs.Auth;

/// <summary>Sent by the mobile app only. The web app sends its refresh token in a cookie and needs no body.</summary>
public sealed class RefreshTokenRequest
{
    [StringLength(200, ErrorMessage = "Refresh token không hợp lệ.")]
    public string? RefreshToken { get; init; }
}
