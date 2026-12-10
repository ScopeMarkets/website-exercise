using TradeApi.Domain;

namespace TradeApi.Infrastructure.Persistence;

/// <summary>Sample trades the API starts with.</summary>
public static class SeedData
{
    private static readonly string[] Symbols = ["EURUSD", "GBPUSD", "USDJPY", "XAUUSD", "BTCUSD"];

    /// <summary>Creates ten trades, three hours apart, ending now, with mixed symbols, sides and statuses.</summary>
    public static IReadOnlyList<Trade> Create() =>
    [
        .. Enumerable.Range(0, 10).Select(i =>
        {
            var trade = Trade.Open(
                Symbols[i % Symbols.Length],
                i % 2 == 0 ? TradeSide.Buy : TradeSide.Sell,
                1000m * (i + 1),
                1.05m + i * 0.025m,
                DateTimeOffset.UtcNow.AddHours(-i * 3));
            return i % 3 == 0 ? trade.Close() : trade;
        }),
    ];
}
