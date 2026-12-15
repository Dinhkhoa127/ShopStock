using System.Net.Http.Headers;
using System.Security.Cryptography;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using ShopStock.Repositories.Entities;
using ShopStock.Repositories.Entities.Enums;
using ShopStock.Services.Security;
using RepositoriesSetup = ShopStock.Repositories.DependencyInjection;

namespace ShopStock.IntegrationTests.Infrastructure;

/// <summary>Runs the real API in memory, pointed at the test database.</summary>
public sealed class ShopStockApiFactory(string connectionString, TimeProvider? clock = null, string? signingKey = null)
    : WebApplicationFactory<Program>
{
    // A new key for every run: nothing secret is needed in the repository or in CI.
    private static readonly string RandomSigningKey = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        // "Testing" loads appsettings.json only: no user-secrets, no migrate-on-startup (the fixture already did it).
        builder.UseEnvironment("Testing");
        builder.UseSetting($"ConnectionStrings:{RepositoriesSetup.ConnectionStringName}", connectionString);
        builder.UseSetting("Jwt:SigningKey", signingKey ?? RandomSigningKey);

        if (clock is not null)
        {
            builder.ConfigureTestServices(services => services.AddSingleton(clock));
        }
    }

    /// <summary>
    /// A client that is already signed in with this role. The token is real, but the user behind it is not in the
    /// database, so this is for testing permissions and endpoints, not the sign-in itself.
    /// </summary>
    public HttpClient CreateClientAs(UserRole role)
    {
        var token = Services.GetRequiredService<IAccessTokenIssuer>()
            .Issue(new User { Id = 1, FullName = "Người dùng thử", Role = role });

        var client = CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token.Value);
        return client;
    }
}
