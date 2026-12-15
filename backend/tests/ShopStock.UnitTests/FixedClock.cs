namespace ShopStock.UnitTests;

/// <summary>A clock that always shows the same time, so tests can check dates exactly.</summary>
internal sealed class FixedClock(DateTimeOffset now) : TimeProvider
{
    public override DateTimeOffset GetUtcNow() => now;
}
