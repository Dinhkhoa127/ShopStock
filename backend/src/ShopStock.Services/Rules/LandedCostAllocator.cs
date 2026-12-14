using ShopStock.Repositories.Entities.Enums;

namespace ShopStock.Services.Rules;

/// <summary>One purchase lot line as the allocator sees it. Amounts are whole VND.</summary>
public readonly record struct LotLineInput(int Quantity, decimal UnitPrice);

/// <summary>Result for one line, in the same order as the input.</summary>
public readonly record struct LineAllocation(decimal LineAmount, decimal AllocatedCost, decimal UnitLandedCost);

/// <summary>
/// Spreads a lot's extra costs (shipping, tax, fees) over its lines: RULE-03.
/// </summary>
public static class LandedCostAllocator
{
    public const int UnitCostDecimals = 4;

    public static IReadOnlyList<LineAllocation> Allocate(
        IReadOnlyList<LotLineInput> lines,
        decimal extraCosts,
        AllocationMethod method)
    {
        ArgumentNullException.ThrowIfNull(lines);
        if (lines.Count == 0)
        {
            throw new ArgumentException("A lot needs at least one line.", nameof(lines));
        }

        var extra = ToWholeVnd(extraCosts, nameof(extraCosts));
        var amounts = new long[lines.Count];
        for (var i = 0; i < lines.Count; i++)
        {
            if (lines[i].Quantity <= 0)
            {
                throw new ArgumentException($"Line {i + 1}: quantity must be greater than 0.", nameof(lines));
            }

            amounts[i] = checked(lines[i].Quantity * ToWholeVnd(lines[i].UnitPrice, nameof(lines)));
        }

        // Weights: line amount (by value) or quantity. If every amount is 0, value cannot split anything,
        // so fall back to quantity.
        var useValue = method == AllocationMethod.ByValue && amounts.Any(amount => amount > 0);
        var weights = useValue ? amounts : lines.Select(line => (long)line.Quantity).ToArray();
        var totalWeight = weights.Aggregate(Int128.Zero, (sum, weight) => sum + weight);

        // Integer maths (Int128), so no rounding error can creep in: floor(extra × weight ÷ total).
        // Rounding down means the shares never add up to more than the extra costs, so the last line,
        // which takes the remainder, can never go negative.
        var allocated = new long[lines.Count];
        long allocatedSoFar = 0;
        for (var i = 0; i < lines.Count - 1; i++)
        {
            allocated[i] = (long)(extra * (Int128)weights[i] / totalWeight);
            allocatedSoFar += allocated[i];
        }

        allocated[^1] = extra - allocatedSoFar;

        var result = new LineAllocation[lines.Count];
        for (var i = 0; i < lines.Count; i++)
        {
            var unitLandedCost = Math.Round(
                (decimal)(amounts[i] + allocated[i]) / lines[i].Quantity,
                UnitCostDecimals,
                MidpointRounding.AwayFromZero);
            result[i] = new LineAllocation(amounts[i], allocated[i], unitLandedCost);
        }

        return result;
    }

    private static long ToWholeVnd(decimal amount, string parameterName)
    {
        if (amount < 0 || amount != decimal.Truncate(amount))
        {
            throw new ArgumentException($"Amounts must be whole VND and not negative (got {amount}).", parameterName);
        }

        return (long)amount;
    }
}
