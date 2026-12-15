using Microsoft.AspNetCore.Identity;
using ShopStock.Repositories.Entities.Enums;

namespace ShopStock.Repositories.Entities;

/// <summary>
/// Table <c>users</c> (database/data-dictionary.md §2). The key, email, password hash and stamps come from Identity.
/// The user name is always the email.
/// </summary>
public class User : IdentityUser<long>
{
    public string FullName { get; set; } = string.Empty;

    public UserRole Role { get; set; }

    public bool IsActive { get; set; } = true;

    /// <summary>True until the user replaces the temporary password they were given (FR-AUTH-03).</summary>
    public bool MustChangePassword { get; set; } = true;

    public DateTime CreatedAt { get; set; }
}
