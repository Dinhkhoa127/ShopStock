using System.ComponentModel.DataAnnotations;
using ShopStock.Repositories.Common;
using ShopStock.Repositories.Entities.Enums;

namespace ShopStock.Services.DTOs.Auth;

/// <summary>
/// Body of <c>POST /api/auth/login</c> (FR-AUTH-01).
/// A class, not a record: a record prints all its values, and passwords must never reach a log (NFR-SEC-12).
/// </summary>
public sealed class LoginRequest
{
    [Required(ErrorMessage = "Vui lòng nhập email.")]
    [StringLength(254, ErrorMessage = "Email tối đa 254 ký tự.")]
    public string Email { get; init; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập mật khẩu.")]
    [StringLength(PasswordPolicy.MaxLength, ErrorMessage = "Mật khẩu tối đa {1} ký tự.")]
    public string Password { get; init; } = string.Empty;

    /// <summary>
    /// Only for the first sign-in with a temporary password: send it after the API answers
    /// <c>auth.password_change_required</c>.
    /// </summary>
    [StringLength(
        PasswordPolicy.MaxLength,
        MinimumLength = PasswordPolicy.MinLength,
        ErrorMessage = "Mật khẩu mới phải từ {2} đến {1} ký tự.")]
    public string? NewPassword { get; init; }

    [Required(ErrorMessage = "Vui lòng cho biết loại ứng dụng.")]
    [EnumDataType(typeof(ClientType), ErrorMessage = "Loại ứng dụng không hợp lệ.")]
    public ClientType? Client { get; init; }
}
