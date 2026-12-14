using ShopStock.Repositories.Entities.Enums;
using ShopStock.Services.Rules;

namespace ShopStock.UnitTests.Rules;

// RULE-03 and the acceptance criteria of US-09.
public sealed class LandedCostAllocatorTests
{
    [Fact]
    public void Rule03_example_last_line_takes_the_remainder()
    {
        LotLineInput[] lines = [new(1, 100_000), new(1, 100_000), new(1, 100_000)];

        var result = LandedCostAllocator.Allocate(lines, 100_000, AllocationMethod.ByValue);

        Assert.Equal([33_333m, 33_333m, 33_334m], result.Select(line => line.AllocatedCost));
        Assert.Equal(133_333m, result[0].UnitLandedCost);
        Assert.Equal(133_334m, result[2].UnitLandedCost);
    }

    [Fact]
    public void Us09_by_value()
    {
        LotLineInput[] lines = [new(10, 100_000), new(5, 200_000)];

        var result = LandedCostAllocator.Allocate(lines, 200_000, AllocationMethod.ByValue);

        Assert.Equal([100_000m, 100_000m], result.Select(line => line.AllocatedCost));
        Assert.Equal([110_000m, 220_000m], result.Select(line => line.UnitLandedCost));
    }

    [Fact]
    public void Us09_by_quantity()
    {
        LotLineInput[] lines = [new(10, 100_000), new(5, 200_000)];

        var result = LandedCostAllocator.Allocate(lines, 200_000, AllocationMethod.ByQuantity);

        Assert.Equal([133_333m, 66_667m], result.Select(line => line.AllocatedCost));
        Assert.Equal(113_333.3m, result[0].UnitLandedCost);
        Assert.Equal(213_333.4m, result[1].UnitLandedCost);
    }

    [Fact]
    public void Unit_landed_cost_keeps_four_decimals()
    {
        LotLineInput[] lines = [new(3, 100_000)];

        var result = LandedCostAllocator.Allocate(lines, 100_000, AllocationMethod.ByValue);

        Assert.Equal(133_333.3333m, result[0].UnitLandedCost);
    }

    [Fact]
    public void No_extra_costs_means_landed_cost_equals_purchase_price()
    {
        LotLineInput[] lines = [new(4, 25_000), new(2, 70_000)];

        var result = LandedCostAllocator.Allocate(lines, 0, AllocationMethod.ByValue);

        Assert.All(result, line => Assert.Equal(0m, line.AllocatedCost));
        Assert.Equal([25_000m, 70_000m], result.Select(line => line.UnitLandedCost));
    }

    [Fact]
    public void By_value_falls_back_to_quantity_when_every_line_is_free()
    {
        LotLineInput[] lines = [new(1, 0), new(3, 0)];

        var result = LandedCostAllocator.Allocate(lines, 40_000, AllocationMethod.ByValue);

        Assert.Equal([10_000m, 30_000m], result.Select(line => line.AllocatedCost));
    }

    [Theory]
    [InlineData(1, AllocationMethod.ByValue)]
    [InlineData(2, AllocationMethod.ByValue)]
    [InlineData(999_999, AllocationMethod.ByValue)]
    [InlineData(1, AllocationMethod.ByQuantity)]
    [InlineData(7_777_777, AllocationMethod.ByQuantity)]
    public void Shares_add_up_exactly_and_are_never_negative(long extra, AllocationMethod method)
    {
        // A free line among priced ones is the case where plain rounding could push the last share below 0.
        LotLineInput[] lines = [new(1, 1), new(1, 1), new(7, 13_500), new(1, 0)];

        var result = LandedCostAllocator.Allocate(lines, extra, method);

        Assert.Equal(extra, result.Sum(line => line.AllocatedCost));
        Assert.All(result, line => Assert.True(line.AllocatedCost >= 0));
    }

    [Fact]
    public void Rejects_bad_input()
    {
        Assert.Throws<ArgumentException>(() => LandedCostAllocator.Allocate([], 0, AllocationMethod.ByValue));
        Assert.Throws<ArgumentException>(() => LandedCostAllocator.Allocate([new(0, 1)], 0, AllocationMethod.ByValue));
        Assert.Throws<ArgumentException>(() => LandedCostAllocator.Allocate([new(1, -1)], 0, AllocationMethod.ByValue));
        Assert.Throws<ArgumentException>(() => LandedCostAllocator.Allocate([new(1, 1)], 0.5m, AllocationMethod.ByValue));
    }
}
