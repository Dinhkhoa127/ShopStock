using Microsoft.AspNetCore.Identity;
using ShopStock.Repositories.Entities;
using ShopStock.Repositories.Entities.Enums;

namespace ShopStock.IntegrationTests.Infrastructure;

/// <summary>Writes accounts straight to the test database. Every call uses a new email, so tests do not meet.</summary>
public static class TestUsers
{
    public const string Password = "correct horse battery";

    public static async Task<User> AddUserAsync(
        this DatabaseFixture database,
        UserRole role = UserRole.Sales,
        bool isActive = true,
        bool mustChangePassword = false)
    {
        var email = $"user-{Guid.NewGuid():N}@example.test";
        var user = new User
        {
            Email = email,
            NormalizedEmail = email.ToUpperInvariant(),
            UserName = email,
            NormalizedUserName = email.ToUpperInvariant(),
            SecurityStamp = Guid.NewGuid().ToString(),
            FullName = "Nguyễn Văn Thử",
            Role = role,
            IsActive = isActive,
            MustChangePassword = mustChangePassword,
            CreatedAt = DateTime.UtcNow,
        };
        user.PasswordHash = new PasswordHasher<User>().HashPassword(user, Password);

        await using var context = database.CreateContext();
        context.Users.Add(user);
        await context.SaveChangesAsync(TestContext.Current.CancellationToken);
        return user;
    }
}
