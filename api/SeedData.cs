namespace TradeApi;

public static class SeedData
{
    public static List<Trade> Create()
    {
        var symbols = new[] { "EURUSD", "GBPUSD", "USDJPY", "XAUUSD", "BTCUSD" };
        return Enumerable.Range(0, 10).Select(i => new Trade(
            Guid.NewGuid(), symbols[i % symbols.Length], i % 2 == 0 ? TradeSide.Buy : TradeSide.Sell,
            1000m * (i + 1), 1.05m + i * 0.025m, i % 3 == 0 ? TradeStatus.Closed : TradeStatus.Open,
            DateTimeOffset.UtcNow.AddHours(-i * 3))).ToList();
    }
}
