using Moq;
using ShopStock.Repositories.Data;
using ShopStock.Repositories.Entities;
using ShopStock.Repositories.Entities.Enums;
using ShopStock.Repositories.Exceptions;
using ShopStock.Repositories.Interfaces;
using ShopStock.Services.DTOs.Warehouses;
using ShopStock.Services.Exceptions;
using ShopStock.Services.Implementations;

namespace ShopStock.UnitTests.Services;

// The service is tested without a database: the unit of work and repository are mocks (ADR-0005).
public sealed class WarehouseServiceTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 14, 3, 0, 0, TimeSpan.Zero);

    private readonly Mock<IWarehouseRepository> _warehouses = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly WarehouseService _service;

    public WarehouseServiceTests()
    {
        _unitOfWork.Setup(unitOfWork => unitOfWork.Warehouses).Returns(_warehouses.Object);
        _service = new WarehouseService(_unitOfWork.Object, new FixedClock(Now));
    }

    private static CancellationToken Cancel => TestContext.Current.CancellationToken;

    [Fact]
    public async Task Create_trims_and_upper_cases_the_code_then_saves_once()
    {
        var request = new CreateWarehouseRequest { Code = " hn-01 ", Name = " Kho Hà Nội ", Type = WarehouseType.Sellable };

        var created = await _service.CreateAsync(request, Cancel);

        Assert.Equal("HN-01", created.Code);
        Assert.Equal("Kho Hà Nội", created.Name);
        _warehouses.Verify(
            repository => repository.AddAsync(
                It.Is<Warehouse>(w => w.Code == "HN-01" && w.CreatedAt == Now.UtcDateTime),
                It.IsAny<CancellationToken>()),
            Times.Once);
        _unitOfWork.Verify(unitOfWork => unitOfWork.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Create_with_a_taken_code_is_a_conflict()
    {
        _unitOfWork
            .Setup(unitOfWork => unitOfWork.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ThrowsAsync(new UniqueConstraintException(UniqueIndexes.WarehouseCode, new InvalidOperationException()));
        var request = new CreateWarehouseRequest { Code = "HCM", Name = "Kho HCM", Type = WarehouseType.Sellable };

        var error = await Assert.ThrowsAsync<ConflictException>(() => _service.CreateAsync(request, Cancel));

        Assert.Equal("warehouse.code_taken", error.Code);
    }

    [Fact]
    public async Task Get_by_unknown_id_is_not_found()
    {
        var error = await Assert.ThrowsAsync<NotFoundException>(() => _service.GetByIdAsync(42, Cancel));

        Assert.Equal("warehouse.not_found", error.Code);
    }
}
