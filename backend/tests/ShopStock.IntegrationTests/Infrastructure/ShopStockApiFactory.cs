using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using RepositoriesSetup = ShopStock.Repositories.DependencyInjection;

namespace ShopStock.IntegrationTests.Infrastructure;

/// <summary>Runs the real API in memory, pointed at the test database.</summary>
public sealed class ShopStockApiFactory(string connectionString) : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        // "Testing" loads appsettings.json only: no user-secrets, no migrate-on-startup (the fixture already did it).
        builder.UseEnvironment("Testing");
        builder.UseSetting($"ConnectionStrings:{RepositoriesSetup.ConnectionStringName}", connectionString);
    }
}
