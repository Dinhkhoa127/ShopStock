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

    /// <summary>
    /// Waits until this many connections are stuck behind a lock. A test that holds the lock itself can then be sure
    /// that its requests really meet, instead of hoping for the right timing.
    /// </summary>
    public async Task WaitForBlockedConnectionsAsync(int count)
    {
        // Its own connection: inside a transaction PostgreSQL keeps showing the first pg_stat_activity it read.
        await using var context = CreateContext();
        for (var attempt = 0; attempt < 200; attempt++)
        {
            var blocked = await context.Database
                .SqlQuery<int>($"""
                    SELECT count(*)::int AS "Value" FROM pg_stat_activity
                    WHERE datname = current_database() AND cardinality(pg_blocking_pids(pid)) > 0
                    """)
                .SingleAsync(TestContext.Current.CancellationToken);
            if (blocked >= count)
            {
                return;
            }

            await Task.Delay(50, TestContext.Current.CancellationToken);
        }

        Assert.Fail($"Expected {count} requests to wait for a lock.");
    }

    public ShopStockDbContext CreateContext() =>
        new(new DbContextOptionsBuilder<ShopStockDbContext>()
            .UseNpgsql(ConnectionString)
            .UseSnakeCaseNamingConvention()
            .Options);
}
