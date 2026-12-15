using System.Net;
using System.Net.Http.Json;
using ShopStock.IntegrationTests.Infrastructure;
using ShopStock.Repositories.Entities.Enums;

namespace ShopStock.IntegrationTests;

// FR-PUR-01.
public sealed class SuppliersEndpointTests(DatabaseFixture database) : IAsyncLifetime
{
    private sealed record SupplierBody(
        long Id, string Name, string? ContactName, string? Phone, string? Email, string? Note, bool IsActive);

    private sealed record PageBody(List<SupplierBody> Items, int TotalCount);

    private sealed record ProblemBody(int Status, string Code);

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
    public async Task A_supplier_can_be_created_found_edited_and_switched_off()
    {
        var name = $"Xưởng may {Guid.NewGuid():N}";
        var response = await _client.PostAsJsonAsync(
            "/api/suppliers", new { name = $" {name} ", contactName = "Chị Lan", phone = "+84 (28) 1234-5678", email = "lan@example.test", note = " " }, Cancel);
        var created = await response.Content.ReadFromJsonAsync<SupplierBody>(Cancel);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal(new SupplierBody(created!.Id, name, "Chị Lan", "+84 (28) 1234-5678", "lan@example.test", null, true), created);
        Assert.Equal(created, await _client.GetFromJsonAsync<SupplierBody>(response.Headers.Location, Cancel));

        var edit = await _client.PutAsJsonAsync(
            $"/api/suppliers/{created.Id}", new { name, phone = "0901234567", isActive = false }, Cancel);
        var edited = await edit.Content.ReadFromJsonAsync<SupplierBody>(Cancel);
        Assert.Equal(new SupplierBody(created.Id, name, null, "0901234567", null, null, false), edited);

        Assert.Empty((await SearchAsync($"search={name}&isActive=true")).Items);
        Assert.Equal(edited, Assert.Single((await SearchAsync($"search={name[^12..].ToUpperInvariant()}")).Items));
    }

    [Theory]
    [InlineData("""{ "name": "" }""")]
    [InlineData("""{ "name": "A", "email": "not an email" }""")]
    [InlineData("""{ "name": "A", "phone": "gọi sau" }""")]
    public async Task Invalid_suppliers_are_refused(string json)
    {
        using var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

        var response = await _client.PostAsync("/api/suppliers", content, Cancel);

        Assert.Equal(new ProblemBody(400, "validation.failed"), await response.Content.ReadFromJsonAsync<ProblemBody>(Cancel));
    }

    [Fact]
    public async Task Update_without_isActive_is_refused_instead_of_switching_the_supplier_off()
    {
        var created = await (await _client.PostAsJsonAsync("/api/suppliers", new { name = "Nhà cung cấp thử" }, Cancel))
            .Content.ReadFromJsonAsync<SupplierBody>(Cancel);

        var response = await _client.PutAsJsonAsync($"/api/suppliers/{created!.Id}", new { name = "Tên mới" }, Cancel);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Unknown_id_is_a_404()
    {
        var response = await _client.GetAsync("/api/suppliers/999999999", Cancel);

        Assert.Equal(new ProblemBody(404, "supplier.not_found"), await response.Content.ReadFromJsonAsync<ProblemBody>(Cancel));
    }

    [Theory]
    [InlineData(UserRole.Warehouse, HttpStatusCode.OK)]
    [InlineData(UserRole.Sales, HttpStatusCode.Forbidden)]
    public async Task Warehouse_staff_can_look_up_suppliers_but_only_the_owner_edits_them(UserRole role, HttpStatusCode reading)
    {
        var supplier = await (await _client.PostAsJsonAsync("/api/suppliers", new { name = "Nhà cung cấp thử" }, Cancel))
            .Content.ReadFromJsonAsync<SupplierBody>(Cancel);
        var path = $"/api/suppliers/{supplier!.Id}";
        var edit = new { name = "Sửa lén", isActive = true };
        using var client = _api.CreateClientAs(role);

        Assert.Equal(reading, (await client.GetAsync("/api/suppliers", Cancel)).StatusCode);
        Assert.Equal(reading, (await client.GetAsync(path, Cancel)).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await client.PostAsJsonAsync("/api/suppliers", edit, Cancel)).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await client.PutAsJsonAsync(path, edit, Cancel)).StatusCode);
    }

    private async Task<PageBody> SearchAsync(string query) =>
        (await _client.GetFromJsonAsync<PageBody>($"/api/suppliers?{query}", Cancel))!;
}
