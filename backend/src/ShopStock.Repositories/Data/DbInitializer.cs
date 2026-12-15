using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ShopStock.Repositories.Entities;
using ShopStock.Repositories.Entities.Enums;

namespace ShopStock.Repositories.Data;

/// <summary>Applies pending migrations and inserts the rows the system cannot start without.</summary>
public static class DbInitializer
{
    /// <param name="firstOwner">Creates the first Owner when there are no users yet. Null skips it.</param>
    public static async Task InitializeAsync(
        ShopStockDbContext context, TimeProvider clock, FirstOwner? firstOwner = null, CancellationToken cancellationToken = default)
    {
        await context.Database.MigrateAsync(cancellationToken);
        await SeedWarehousesAsync(context, clock, cancellationToken);
        if (firstOwner is not null)
        {
            await SeedFirstOwnerAsync(context, clock, firstOwner, cancellationToken);
        }
    }

    // Only an Owner can create users (FR-AUTH-03), so the very first one has to come from the configuration.
    private static async Task SeedFirstOwnerAsync(
        ShopStockDbContext context, TimeProvider clock, FirstOwner firstOwner, CancellationToken cancellationToken)
    {
        if (await context.Users.AnyAsync(cancellationToken))
        {
            return;
        }

        var email = firstOwner.Email.Trim();
        var owner = new User
        {
            Email = email,
            NormalizedEmail = email.ToUpperInvariant(),
            UserName = email,
            NormalizedUserName = email.ToUpperInvariant(),
            SecurityStamp = Guid.NewGuid().ToString(),
            FullName = firstOwner.FullName,
            Role = UserRole.Owner,
            MustChangePassword = true, // the configured password works only until the first sign-in
            CreatedAt = clock.GetUtcNow().UtcDateTime,
        };
        owner.PasswordHash = new PasswordHasher<User>().HashPassword(owner, firstOwner.TemporaryPassword);

        context.Users.Add(owner);
        await context.SaveChangesAsync(cancellationToken);
    }

    // US-04: the system starts with one warehouse of each type.
    private static async Task SeedWarehousesAsync(ShopStockDbContext context, TimeProvider clock, CancellationToken cancellationToken)
    {
        if (await context.Warehouses.AnyAsync(cancellationToken))
        {
            return;
        }

        var now = clock.GetUtcNow().UtcDateTime;
        context.Warehouses.AddRange(
            new Warehouse { Code = "MAIN", Name = "Kho chính", Type = WarehouseType.Sellable, CreatedAt = now },
            new Warehouse { Code = "RETURNS", Name = "Kho chờ kiểm hàng trả", Type = WarehouseType.ReturnHold, CreatedAt = now },
            new Warehouse { Code = "DAMAGED", Name = "Kho hàng hỏng", Type = WarehouseType.Damaged, CreatedAt = now });
        await context.SaveChangesAsync(cancellationToken);
    }
}
