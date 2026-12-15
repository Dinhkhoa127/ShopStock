using ShopStock.Repositories.Data;

namespace ShopStock.API.Extensions;

internal static class DatabaseInitializationExtensions
{
    /// <summary>
    /// Applies migrations and seed data at start-up when <c>Database:MigrateOnStartup</c> is true
    /// (on in Development). Production runs migrations as a separate deploy step instead.
    /// </summary>
    public static async Task InitializeDatabaseIfEnabledAsync(this WebApplication app)
    {
        if (!app.Configuration.GetValue<bool>("Database:MigrateOnStartup"))
        {
            return;
        }

        await using var scope = app.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<ShopStockDbContext>();
        var clock = scope.ServiceProvider.GetRequiredService<TimeProvider>();
        await DbInitializer.InitializeAsync(context, clock, ReadFirstOwner(app.Configuration));
    }

    // Section "FirstOwner", from user-secrets or environment variables: it holds a password.
    private static FirstOwner? ReadFirstOwner(IConfiguration configuration)
    {
        var section = configuration.GetSection("FirstOwner");
        return section["Email"] is { Length: > 0 } email && section["TemporaryPassword"] is { Length: > 0 } password
            ? new FirstOwner(email, section["FullName"] ?? "Owner", password)
            : null;
    }
}
