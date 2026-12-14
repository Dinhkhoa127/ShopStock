using System.Net;
using System.Net.Http.Json;
using ShopStock.IntegrationTests.Infrastructure;

namespace ShopStock.IntegrationTests;

// NFR-MNT-06: /health reports API and database status.
public sealed class HealthEndpointTests(DatabaseFixture database)
{
    private sealed record HealthBody(string Status, Dictionary<string, string> Checks);

    [Fact]
    public async Task Healthy_when_the_database_answers()
    {
        await using var api = new ShopStockApiFactory(database.ConnectionString);
        using var client = api.CreateClient();

        var response = await client.GetAsync("/health", TestContext.Current.CancellationToken);
        var body = await response.Content.ReadFromJsonAsync<HealthBody>(TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("Healthy", body?.Status);
        Assert.Equal("Healthy", body?.Checks["database"]);
    }

    [Fact]
    public async Task Unhealthy_when_the_database_is_unreachable()
    {
        // Port 1 has nothing listening, so the database check must fail.
        await using var api = new ShopStockApiFactory("Host=127.0.0.1;Port=1;Database=x;Username=x;Password=x;Timeout=2");
        using var client = api.CreateClient();

        var response = await client.GetAsync("/health", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
    }
}
