using System.Net;
using System.Net.Http.Json;
using ShopStock.IntegrationTests.Infrastructure;
using ShopStock.Repositories.Entities.Enums;

namespace ShopStock.IntegrationTests;

// FR-WH-01 and US-04, through every layer: controller → service → unit of work → repository → PostgreSQL.
public sealed class WarehousesEndpointTests(DatabaseFixture database) : IAsyncLifetime
{
    // Wire format on purpose: enums must travel as snake_case text, like in the database.
    private sealed record WarehouseBody(long Id, string Code, string Name, string Type, bool IsActive);

    private sealed record PageBody(List<WarehouseBody> Items, int Page, int PageSize, int TotalCount);

    private sealed record ProblemBody(int Status, string Title, string Code);

    private ShopStockApiFactory _api = null!;
    private HttpClient _client = null!;

    private static CancellationToken Cancel => TestContext.Current.CancellationToken;

    public ValueTask InitializeAsync()
    {
        _api = new ShopStockApiFactory(database.ConnectionString);
        _client = _api.CreateClientAs(UserRole.Owner);
        return ValueTask.CompletedTask;
    }

    public async ValueTask DisposeAsync()
    {
        _client.Dispose();
        await _api.DisposeAsync();
    }

    [Fact]
    public async Task The_system_starts_with_one_warehouse_of_each_type()
    {
        var page = await _client.GetFromJsonAsync<PageBody>("/api/warehouses", Cancel);

        Assert.NotNull(page);
        Assert.Contains(page.Items, w => w is { Code: "MAIN", Type: "sellable" });
        Assert.Contains(page.Items, w => w is { Code: "RETURNS", Type: "return_hold" });
        Assert.Contains(page.Items, w => w is { Code: "DAMAGED", Type: "damaged" });
    }

    [Fact]
    public async Task Created_warehouse_can_be_read_back_and_its_code_cannot_be_reused()
    {
        var code = $"T{Guid.NewGuid():N}"[..12];

        var created = await _client.PostAsJsonAsync(
            "/api/warehouses", new { code = $" {code.ToLowerInvariant()} ", name = "Kho thử", type = "sellable" }, Cancel);
        var body = await created.Content.ReadFromJsonAsync<WarehouseBody>(Cancel);

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal(code.ToUpperInvariant(), body?.Code);

        var readBack = await _client.GetFromJsonAsync<WarehouseBody>(created.Headers.Location, Cancel);
        Assert.Equal(body, readBack);

        var duplicate = await _client.PostAsJsonAsync(
            "/api/warehouses", new { code, name = "Kho trùng", type = "damaged" }, Cancel);
        var problem = await duplicate.Content.ReadFromJsonAsync<ProblemBody>(Cancel);

        Assert.Equal(HttpStatusCode.Conflict, duplicate.StatusCode);
        Assert.Equal("warehouse.code_taken", problem?.Code);
    }

    [Fact]
    public async Task Unknown_id_is_a_404_problem_with_a_code()
    {
        var response = await _client.GetAsync("/api/warehouses/999999999", Cancel);
        var problem = await response.Content.ReadFromJsonAsync<ProblemBody>(Cancel);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("warehouse.not_found", problem?.Code);
    }

    [Fact]
    public async Task Invalid_body_is_rejected_before_reaching_the_service()
    {
        var response = await _client.PostAsJsonAsync("/api/warehouses", new { code = "bad code!", name = "" }, Cancel);
        var problem = await response.Content.ReadFromJsonAsync<ProblemBody>(Cancel);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("validation.failed", problem?.Code);
    }
}
