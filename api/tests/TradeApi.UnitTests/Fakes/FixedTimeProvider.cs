namespace TradeApi.UnitTests.Fakes;

/// <summary>Clock that always returns the given time.</summary>
public sealed class FixedTimeProvider(DateTimeOffset now) : TimeProvider
{
    /// <inheritdoc />
    public override DateTimeOffset GetUtcNow() => now;
}
