using ShopStock.Repositories.Entities.Enums;

namespace ShopStock.Services.DTOs.Auth;

/// <summary>Who is signed in. The role decides which menus the app shows; the server still checks every call.</summary>
public sealed record SignedInUserDto(long Id, string Email, string FullName, UserRole Role);
