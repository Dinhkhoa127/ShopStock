using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Npgsql;
using ShopStock.IntegrationTests.Infrastructure;
using ShopStock.Repositories.Data;

// One database for the whole test run, rebuilt once at the start.
[assembly: AssemblyFixture(typeof(DatabaseFixture))]

namespace ShopStock.IntegrationTests.Infrastructure;

/// <summary>
/// A real PostgreSQL database used only by tests. It is dropped and rebuilt from the migrations at the start
/// of every run, so tests always see the same schema and seed data. The connection string comes from
/// user-secrets on a developer machine or from the <c>ConnectionStrings__ShopStockTest</c> environment variable in CI.
/// </summary>
public sealed class DatabaseFixture : IAsyncLifetime
{
    public const string ConnectionStringName = "ShopStockTest";

    public string ConnectionString { get; private set; } = string.Empty;

    public async ValueTask InitializeAsync()
    {
        var configuration = new ConfigurationBuilder()
            .AddUserSecrets<DatabaseFixture>(optional: true)
            .AddEnvironmentVariables()
            .Build();

        ConnectionString = configuration.GetConnectionString(ConnectionStringName)
            ?? throw new InvalidOperationException(
                $"Connection string '{ConnectionStringName}' is missing. See backend/README.md, section 'Test'.");

        // The database is deleted on every run: refuse anything that does not look like a test database.
        var database = new NpgsqlConnectionStringBuilder(ConnectionString).Database;
        if (database is null || !database.EndsWith("_test", StringComparison.Ordinal))
        {
            throw new InvalidOperationException(
                $"Refusing to use database '{database}': its name must end with '_test', because tests drop and rebuild it.");
        }

        await using var context = CreateContext();
        await context.Database.EnsureDeletedAsync();
        await DbInitializer.InitializeAsync(context, TimeProvider.System);
    }

    // The database is kept after the run, so a failed test can be inspected.
    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    public ShopStockDbContext CreateContext() =>
        new(new DbContextOptionsBuilder<ShopStockDbContext>()
            .UseNpgsql(ConnectionString)
            .UseSnakeCaseNamingConvention()
            .Options);
}
