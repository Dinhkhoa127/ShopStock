namespace ShopStock.IntegrationTests.Infrastructure;

/// <summary>The real time plus an offset, so a test can jump 7 days ahead instead of waiting.</summary>
public sealed class AdjustableClock : TimeProvider
{
    private TimeSpan _offset = TimeSpan.Zero;

    public override DateTimeOffset GetUtcNow() => base.GetUtcNow() + _offset;

    public void Advance(TimeSpan time) => _offset += time;
}
