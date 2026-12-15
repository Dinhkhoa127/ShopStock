using System.Net;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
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
    public async Task A_warehouse_can_be_renamed_but_not_take_a_code_in_use()
    {
        var warehouse = await AddAsync("sellable");

        var renamed = await UpdateAsync(warehouse, name: "Kho tầng 2");
        Assert.Equal(warehouse with { Name = "Kho tầng 2" }, await renamed.Content.ReadFromJsonAsync<WarehouseBody>(Cancel));

        var clash = await UpdateAsync(warehouse with { Code = "main" });
        var problem = await clash.Content.ReadFromJsonAsync<ProblemBody>(Cancel);
        Assert.Equal((409, "warehouse.code_taken"), (problem!.Status, problem.Code));
    }

    // The only test class that touches "return_hold" warehouses, and its tests run one after the other.
    [Fact]
    public async Task The_last_active_warehouse_of_a_type_cannot_be_switched_off()
    {
        var page = await _client.GetFromJsonAsync<PageBody>("/api/warehouses", Cancel);
        var returns = page!.Items.Single(warehouse => warehouse.Code == "RETURNS");

        var refused = await UpdateAsync(returns, isActive: false);
        var problem = await refused.Content.ReadFromJsonAsync<ProblemBody>(Cancel);
        Assert.Equal((422, "warehouse.last_of_type"), (problem!.Status, problem.Code));

        // With a second one it is allowed. Two people switching off one each at the same moment must not both succeed.
        var second = await AddAsync("return_hold");
        await using var context = database.CreateContext();
        await using var blocker = await context.Database.BeginTransactionAsync(Cancel);
        await context.Database.ExecuteSqlAsync($"SELECT 1 FROM warehouses WHERE type = 'return_hold' FOR UPDATE", Cancel);
        var requests = new[] { UpdateAsync(returns, isActive: false), UpdateAsync(second, isActive: false) };
        await database.WaitForBlockedConnectionsAsync(requests.Length);
        await blocker.CommitAsync(Cancel);
        var responses = await Task.WhenAll(requests);

        Assert.Equal(
            [HttpStatusCode.OK, HttpStatusCode.UnprocessableEntity],
            responses.Select(response => response.StatusCode).Order());

        // Leave one active warehouse of the type, the original one, as the other tests expect.
        Assert.Equal(HttpStatusCode.OK, (await UpdateAsync(returns, isActive: true)).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await UpdateAsync(second, isActive: false)).StatusCode);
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

    private async Task<WarehouseBody> AddAsync(string type)
    {
        var code = $"T{Guid.NewGuid():N}"[..12].ToUpperInvariant();
        var response = await _client.PostAsJsonAsync("/api/warehouses", new { code, name = "Kho thử", type }, Cancel);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<WarehouseBody>(Cancel))!;
    }

    private Task<HttpResponseMessage> UpdateAsync(WarehouseBody warehouse, string? name = null, bool? isActive = null) =>
        _client.PutAsJsonAsync(
            $"/api/warehouses/{warehouse.Id}",
            new { code = warehouse.Code, name = name ?? warehouse.Name, isActive = isActive ?? warehouse.IsActive },
            Cancel);
}
