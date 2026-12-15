using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using ShopStock.API.Controllers;
using ShopStock.IntegrationTests.Infrastructure;
using ShopStock.Repositories.Entities.Enums;

namespace ShopStock.IntegrationTests;

// NFR-SEC-03 (deny by default) and NFR-SEC-04 (permissions checked on the server). The first two tests read the
// list of endpoints from the running API, so an endpoint added later is covered without touching this file.
public sealed class AccessControlTests(DatabaseFixture database) : IAsyncLifetime
{
    // The complete list of what works without signing in. Adding to it should be a conscious decision.
    private static readonly string[] OpenToEveryone = ["/api/auth/login", "/api/auth/refresh", "/health"];

    private sealed record ProblemBody(int Status, string Code);

    private ShopStockApiFactory _api = null!;

    private static CancellationToken Cancel => TestContext.Current.CancellationToken;

    public ValueTask InitializeAsync()
    {
        _api = new ShopStockApiFactory(database.ConnectionString);
        return ValueTask.CompletedTask;
    }

    public ValueTask DisposeAsync() => _api.DisposeAsync();

    [Fact]
    public async Task Every_endpoint_outside_the_open_list_answers_401_without_a_token()
    {
        using var client = _api.CreateClient();
        var closed = Endpoints().Where(endpoint => !OpenToEveryone.Contains(PathOf(endpoint))).ToList();
        Assert.NotEmpty(closed);

        foreach (var endpoint in closed)
        {
            var method = endpoint.Metadata.GetMetadata<IHttpMethodMetadata>()?.HttpMethods[0] ?? "GET";
            using var request = new HttpRequestMessage(new HttpMethod(method), PathOf(endpoint).Replace("{id:long}", "1"));
            using var response = await client.SendAsync(request, Cancel);

            Assert.True(
                response.StatusCode == HttpStatusCode.Unauthorized,
                $"{method} {PathOf(endpoint)} answered {(int)response.StatusCode} without a token.");
        }
    }

    [Fact]
    public void Every_business_endpoint_names_the_permission_it_needs()
    {
        // Signing in and out is for every role, so the auth controller has no permission to name.
        var withoutPermission = Endpoints()
            .Where(endpoint => endpoint.Metadata.GetMetadata<ControllerActionDescriptor>() is { } action
                && action.ControllerTypeInfo != typeof(AuthController))
            .Where(endpoint => endpoint.Metadata.GetOrderedMetadata<IAuthorizeData>().All(data => data.Policy is null))
            .Select(endpoint => endpoint.DisplayName);

        Assert.Empty(withoutPermission);
    }

    [Theory]
    [InlineData(UserRole.Owner, HttpStatusCode.Created)]
    [InlineData(UserRole.Warehouse, HttpStatusCode.Forbidden)]
    [InlineData(UserRole.Sales, HttpStatusCode.Forbidden)]
    public async Task Only_the_owner_creates_warehouses(UserRole role, HttpStatusCode expected)
    {
        using var client = _api.CreateClientAs(role);

        var response = await client.PostAsJsonAsync(
            "/api/warehouses", new { code = $"P{Guid.NewGuid():N}"[..12], name = "Kho thử quyền", type = "sellable" }, Cancel);

        Assert.Equal(expected, response.StatusCode);
        if (expected == HttpStatusCode.Forbidden)
        {
            var problem = await response.Content.ReadFromJsonAsync<ProblemBody>(Cancel);
            Assert.Equal("auth.forbidden", problem?.Code);
        }
    }

    [Theory]
    [InlineData(UserRole.Owner)]
    [InlineData(UserRole.Warehouse)]
    [InlineData(UserRole.Sales)]
    public async Task Every_role_sees_the_warehouses(UserRole role)
    {
        using var client = _api.CreateClientAs(role);

        var response = await client.GetAsync("/api/warehouses", Cancel);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    private IEnumerable<RouteEndpoint> Endpoints() =>
        _api.Services.GetRequiredService<EndpointDataSource>().Endpoints.OfType<RouteEndpoint>();

    private static string PathOf(RouteEndpoint endpoint) => "/" + endpoint.RoutePattern.RawText?.TrimStart('/');
}
