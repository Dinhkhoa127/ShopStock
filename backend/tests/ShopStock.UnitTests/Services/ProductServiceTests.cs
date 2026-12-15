using Moq;
using ShopStock.Repositories.Data;
using ShopStock.Repositories.Entities;
using ShopStock.Repositories.Entities.Enums;
using ShopStock.Repositories.Exceptions;
using ShopStock.Repositories.Interfaces;
using ShopStock.Services.DTOs.Products;
using ShopStock.Services.Exceptions;
using ShopStock.Services.Implementations;

namespace ShopStock.UnitTests.Services;

public sealed class ProductServiceTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 15, 3, 0, 0, TimeSpan.Zero);

    private readonly Mock<IProductRepository> _products = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly ProductService _service;

    public ProductServiceTests()
    {
        _unitOfWork.Setup(unitOfWork => unitOfWork.Products).Returns(_products.Object);
        _service = new ProductService(_unitOfWork.Object, new FixedClock(Now));
    }

    private static CancellationToken Cancel => TestContext.Current.CancellationToken;

    [Theory]
    [InlineData(UniqueIndexes.ProductSku, "product.sku_taken")]
    [InlineData(UniqueIndexes.ProductBarcode, "product.barcode_taken")]
    public async Task The_index_that_refused_the_save_decides_the_message(string indexName, string expectedCode)
    {
        _unitOfWork
            .Setup(unitOfWork => unitOfWork.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ThrowsAsync(new UniqueConstraintException(indexName, new InvalidOperationException()));

        var error = await Assert.ThrowsAsync<ConflictException>(
            () => _service.CreateAsync(new CreateProductRequest { Sku = "A1", Name = "Áo" }, Cancel));

        Assert.Equal(expectedCode, error.Code);
    }

    [Fact]
    public async Task Update_keeps_the_creation_time_and_moves_the_update_time()
    {
        var createdAt = Now.UtcDateTime.AddDays(-30);
        var product = new Product { Id = 7, Sku = "A1", Name = "Áo", CreatedAt = createdAt, UpdatedAt = createdAt };
        _products.Setup(repository => repository.GetByIdAsync(7, It.IsAny<CancellationToken>())).ReturnsAsync(product);

        var updated = await _service.UpdateAsync(
            7, new UpdateProductRequest { Sku = "a2", Name = "Áo mới", Status = ProductStatus.Inactive }, Cancel);

        Assert.Equal((createdAt, Now.UtcDateTime), (updated.CreatedAt, updated.UpdatedAt));
        Assert.Equal(("A2", ProductStatus.Inactive), (updated.Sku, updated.Status));
        _unitOfWork.Verify(unitOfWork => unitOfWork.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Update_of_an_unknown_product_saves_nothing()
    {
        var error = await Assert.ThrowsAsync<NotFoundException>(() => _service.UpdateAsync(
            42, new UpdateProductRequest { Sku = "A1", Name = "Áo", Status = ProductStatus.Active }, Cancel));

        Assert.Equal("product.not_found", error.Code);
        _unitOfWork.Verify(unitOfWork => unitOfWork.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }
}
