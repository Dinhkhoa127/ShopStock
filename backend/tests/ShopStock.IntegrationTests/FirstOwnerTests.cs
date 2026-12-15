using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using ShopStock.IntegrationTests.Infrastructure;
using ShopStock.Repositories.Data;
using ShopStock.Repositories.Entities;
using ShopStock.Repositories.Entities.Enums;

namespace ShopStock.IntegrationTests;

// Needs a database without users, so it gets one of its own.
public sealed class FirstOwnerTests(DatabaseFixture database)
{
    private static CancellationToken Cancel => TestContext.Current.CancellationToken;

    [Fact]
    public async Task An_empty_database_gets_one_owner_who_must_change_the_password()
    {
        var connection = new NpgsqlConnectionStringBuilder(database.ConnectionString) { Database = "shopstock_first_owner_test" };
        await using var context = new ShopStockDbContext(new DbContextOptionsBuilder<ShopStockDbContext>()
            .UseNpgsql(connection.ConnectionString)
            .UseSnakeCaseNamingConvention()
            .Options);
        await context.Database.EnsureDeletedAsync(Cancel);

        try
        {
            await DbInitializer.InitializeAsync(
                context, TimeProvider.System, new FirstOwner("owner@example.test", "Chủ cửa hàng", "temporary one"), Cancel);
            // Starting again, even with other values, must not add a second owner or reset the first one's password.
            await DbInitializer.InitializeAsync(
                context, TimeProvider.System, new FirstOwner("other@example.test", "Người khác", "temporary two"), Cancel);

            var owner = await context.Users.AsNoTracking().SingleAsync(Cancel);
            Assert.Equal(("owner@example.test", UserRole.Owner, true, true), (owner.Email, owner.Role, owner.IsActive, owner.MustChangePassword));
            Assert.Equal(
                PasswordVerificationResult.Success,
                new PasswordHasher<User>().VerifyHashedPassword(owner, owner.PasswordHash!, "temporary one"));
        }
        finally
        {
            await context.Database.EnsureDeletedAsync(CancellationToken.None);
        }
    }
}
