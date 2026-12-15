using System.Net;
using System.Net.Http.Json;
using ShopStock.IntegrationTests.Infrastructure;
using ShopStock.Repositories.Entities.Enums;

namespace ShopStock.IntegrationTests;

// US-03: FR-PRD-01 (create, edit), FR-PRD-02 (search), FR-PRD-04 (inactive instead of deleted).
public sealed class ProductsEndpointTests(DatabaseFixture database) : IAsyncLifetime
{
    private sealed record ProductBody(
        long Id, string Sku, string Name, string? Barcode, string Unit, decimal? SellingPrice,
        int? WeightGrams, int LowStockThreshold, string Status, DateTime CreatedAt, DateTime UpdatedAt);

    private sealed record PageBody(List<ProductBody> Items, int TotalCount);

    private sealed record ProblemBody(int Status, string Code);

    private ShopStockApiFactory _api = null!;
    private HttpClient _client = null!;

    private static CancellationToken Cancel => TestContext.Current.CancellationToken;

    public ValueTask InitializeAsync()
    {
        _api = new ShopStockApiFactory(database.ConnectionString);
        _client = _api.CreateClientAs(UserRole.Warehouse); // the least powerful role that may edit products
        return ValueTask.CompletedTask;
    }

    public async ValueTask DisposeAsync()
    {
        _client.Dispose();
        await _api.DisposeAsync();
    }

    [Fact]
    public async Task A_new_product_is_cleaned_up_active_and_can_be_read_back()
    {
        var sku = NewCode();

        var response = await CreateAsync(new
        {
            sku = $" {sku.ToLowerInvariant()} ",
            name = " Áo thun cổ tròn ",
            barcode = "  ",
            weightGrams = 200,
        });
        var created = await response.Content.ReadFromJsonAsync<ProductBody>(Cancel);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(created);
        Assert.Equal((sku, "Áo thun cổ tròn", null), (created.Sku, created.Name, created.Barcode));
        Assert.Equal((null, "cái", 0, "active"), (created.SellingPrice, created.Unit, created.LowStockThreshold, created.Status));

        var readBack = await _client.GetFromJsonAsync<ProductBody>(response.Headers.Location, Cancel);
        Assert.Equal((created.Id, created.Sku, created.WeightGrams), (readBack!.Id, readBack.Sku, readBack.WeightGrams));
    }

    [Fact]
    public async Task A_taken_sku_and_a_taken_barcode_are_told_apart()
    {
        var (sku, barcode) = (NewCode(), NewCode());
        await AddAsync(sku, barcode: barcode);

        var sameSku = await ReadProblemAsync(await CreateAsync(new { sku = sku.ToLowerInvariant(), name = "Trùng mã" }));
        var sameBarcode = await ReadProblemAsync(await CreateAsync(new { sku = NewCode(), name = "Trùng mã vạch", barcode }));

        Assert.Equal(new ProblemBody(409, "product.sku_taken"), sameSku);
        Assert.Equal(new ProblemBody(409, "product.barcode_taken"), sameBarcode);
    }

    [Fact]
    public async Task Any_number_of_products_can_have_no_barcode()
    {
        await AddAsync(NewCode(), barcode: "");
        await AddAsync(NewCode(), barcode: null);
    }

    [Fact]
    public async Task Update_replaces_every_field_and_can_retire_the_product()
    {
        var product = await AddAsync(NewCode(), barcode: NewCode());

        var response = await _client.PutAsJsonAsync(
            $"/api/products/{product.Id}",
            new { sku = product.Sku, name = "Tên mới", unit = "hộp", lowStockThreshold = 5, status = "inactive" },
            Cancel);
        var updated = await response.Content.ReadFromJsonAsync<ProductBody>(Cancel);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(updated);
        Assert.Equal(("Tên mới", "hộp", 5, "inactive"), (updated.Name, updated.Unit, updated.LowStockThreshold, updated.Status));
        Assert.Null(updated.Barcode); // not sent, so it is gone: PUT replaces the whole product
        Assert.True(updated.UpdatedAt > product.UpdatedAt);

        // Retired, not deleted: old documents must still be able to show it.
        Assert.Equal("inactive", (await _client.GetFromJsonAsync<ProductBody>($"/api/products/{product.Id}", Cancel))?.Status);
    }

    [Fact]
    public async Task Update_cannot_take_the_sku_of_another_product()
    {
        var (first, second) = (await AddAsync(NewCode()), await AddAsync(NewCode()));

        var response = await _client.PutAsJsonAsync(
            $"/api/products/{second.Id}", new { sku = first.Sku, name = second.Name, status = "active" }, Cancel);

        Assert.Equal(new ProblemBody(409, "product.sku_taken"), await ReadProblemAsync(response));
    }

    [Fact]
    public async Task Unknown_id_is_a_404_for_reading_and_for_editing()
    {
        var read = await _client.GetAsync("/api/products/999999999", Cancel);
        var edit = await _client.PutAsJsonAsync(
            "/api/products/999999999", new { sku = NewCode(), name = "Không có", status = "active" }, Cancel);

        Assert.Equal(new ProblemBody(404, "product.not_found"), await ReadProblemAsync(read));
        Assert.Equal(new ProblemBody(404, "product.not_found"), await ReadProblemAsync(edit));
    }

    [Theory]
    [InlineData("""{ "name": "Thiếu mã" }""")]
    [InlineData("""{ "sku": "có dấu", "name": "Mã sai" }""")]
    [InlineData("""{ "sku": "X1", "name": "   " }""")]
    [InlineData("""{ "sku": "X1", "name": "Khối lượng âm", "weightGrams": -1 }""")]
    public async Task Invalid_products_are_refused(string json)
    {
        using var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

        var response = await _client.PostAsync("/api/products", content, Cancel);

        Assert.Equal(new ProblemBody(400, "validation.failed"), await ReadProblemAsync(response));
    }

    [Fact]
    public async Task Update_without_a_status_is_refused_instead_of_guessing_one()
    {
        var product = await AddAsync(NewCode());

        var response = await _client.PutAsJsonAsync(
            $"/api/products/{product.Id}", new { sku = product.Sku, name = product.Name }, Cancel);

        Assert.Equal(new ProblemBody(400, "validation.failed"), await ReadProblemAsync(response));
    }

    [Fact]
    public async Task Search_finds_part_of_the_name_sku_or_barcode_in_any_case()
    {
        var word = NewCode();
        var byName = await AddAsync(NewCode(), name: $"Áo khoác {word} màu đen");
        var bySku = await AddAsync($"SKU-{word}-01");
        var byBarcode = await AddAsync(NewCode(), barcode: $"893{word}");

        var page = await SearchAsync($"search={word.ToLowerInvariant()}");

        Assert.Equal(new[] { byName.Id, bySku.Id, byBarcode.Id }.Order(), page.Items.Select(product => product.Id).Order());
        Assert.Equal(3, page.TotalCount);
    }

    [Fact]
    public async Task Percent_and_underscore_are_searched_as_normal_characters()
    {
        var word = NewCode();
        var match = await AddAsync(NewCode(), name: $"{word} cotton 50% co_giãn");
        await AddAsync(NewCode(), name: $"{word} cotton 500 co-giãn");

        Assert.Equal(match.Id, Assert.Single((await SearchAsync($"search={Uri.EscapeDataString($"{word} cotton 50%")}")).Items).Id);
        Assert.Equal(match.Id, Assert.Single((await SearchAsync($"search={Uri.EscapeDataString("50% co_giãn")}")).Items).Id);
    }

    [Fact]
    public async Task The_list_can_be_filtered_by_status_and_split_into_pages_by_name()
    {
        var word = NewCode();
        var b = await AddAsync(NewCode(), name: $"{word} B");
        var a = await AddAsync(NewCode(), name: $"{word} A");
        var retired = await AddAsync(NewCode(), name: $"{word} C");
        await _client.PutAsJsonAsync(
            $"/api/products/{retired.Id}", new { sku = retired.Sku, name = retired.Name, status = "inactive" }, Cancel);

        var active = await SearchAsync($"search={word}&status=active&page=1&pageSize=1");
        var secondPage = await SearchAsync($"search={word}&status=active&page=2&pageSize=1");
        var inactive = await SearchAsync($"search={word}&status=inactive");

        Assert.Equal((a.Id, 2), (Assert.Single(active.Items).Id, active.TotalCount));
        Assert.Equal(b.Id, Assert.Single(secondPage.Items).Id);
        Assert.Equal(retired.Id, Assert.Single(inactive.Items).Id);
    }

    [Fact]
    public async Task Sales_can_look_but_not_edit()
    {
        var product = await AddAsync(NewCode());
        using var sales = _api.CreateClientAs(UserRole.Sales);
        var body = new { sku = product.Sku, name = "Sửa lén", status = "active" };

        Assert.Equal(HttpStatusCode.OK, (await sales.GetAsync($"/api/products/{product.Id}", Cancel)).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await sales.PostAsJsonAsync("/api/products", body, Cancel)).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await sales.PutAsJsonAsync($"/api/products/{product.Id}", body, Cancel)).StatusCode);
    }

    [Fact]
    public async Task The_owner_sets_the_price_and_warehouse_edits_leave_it_alone()
    {
        var product = await AddAsync(NewCode());
        using var owner = _api.CreateClientAs(UserRole.Owner);

        var response = await SetPriceAsync(owner, product.Id, """{ "sellingPrice": 150000 }""");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(150000m, (await response.Content.ReadFromJsonAsync<ProductBody>(Cancel))!.SellingPrice);

        // A hand-made request with a price in it must not get around the permission.
        var edit = await _client.PutAsJsonAsync(
            $"/api/products/{product.Id}", new { sku = product.Sku, name = "Tên mới", sellingPrice = 1, status = "active" }, Cancel);
        Assert.Equal(HttpStatusCode.OK, edit.StatusCode);

        var readBack = await _client.GetFromJsonAsync<ProductBody>($"/api/products/{product.Id}", Cancel);
        Assert.Equal(("Tên mới", 150000m), (readBack!.Name, readBack.SellingPrice));
    }

    [Theory]
    [InlineData(UserRole.Warehouse)]
    [InlineData(UserRole.Sales)]
    public async Task Only_the_owner_can_set_a_price(UserRole role)
    {
        var product = await AddAsync(NewCode());
        using var client = _api.CreateClientAs(role);

        var response = await SetPriceAsync(client, product.Id, """{ "sellingPrice": 1 }""");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        Assert.Null((await _client.GetFromJsonAsync<ProductBody>($"/api/products/{product.Id}", Cancel))!.SellingPrice);
    }

    [Theory]
    [InlineData("{ }")]
    [InlineData("""{ "sellingPrice": null }""")]
    [InlineData("""{ "sellingPrice": -1 }""")]
    [InlineData("""{ "sellingPrice": 1000.5 }""")]
    public async Task Invalid_prices_are_refused(string json)
    {
        var product = await AddAsync(NewCode());
        using var owner = _api.CreateClientAs(UserRole.Owner);

        Assert.Equal(new ProblemBody(400, "validation.failed"), await ReadProblemAsync(await SetPriceAsync(owner, product.Id, json)));
    }

    [Fact]
    public async Task Setting_the_price_of_an_unknown_product_is_a_404()
    {
        using var owner = _api.CreateClientAs(UserRole.Owner);

        var response = await SetPriceAsync(owner, 999999999, """{ "sellingPrice": 1 }""");

        Assert.Equal(new ProblemBody(404, "product.not_found"), await ReadProblemAsync(response));
    }

    // ---- Helpers

    // All tests share one database, so every test makes up its own codes.
    private static string NewCode() => Guid.NewGuid().ToString("N")[..12].ToUpperInvariant();

    private Task<HttpResponseMessage> CreateAsync(object body) => _client.PostAsJsonAsync("/api/products", body, Cancel);

    private async Task<ProductBody> AddAsync(string sku, string name = "Sản phẩm thử", string? barcode = null)
    {
        var response = await CreateAsync(new { sku, name, barcode });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<ProductBody>(Cancel))!;
    }

    private static async Task<HttpResponseMessage> SetPriceAsync(HttpClient client, long productId, string json)
    {
        using var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
        return await client.PutAsync($"/api/products/{productId}/selling-price", content, Cancel);
    }

    private async Task<PageBody> SearchAsync(string query) =>
        (await _client.GetFromJsonAsync<PageBody>($"/api/products?{query}", Cancel))!;

    private static async Task<ProblemBody> ReadProblemAsync(HttpResponseMessage response) =>
        (await response.Content.ReadFromJsonAsync<ProblemBody>(Cancel))!;
}
