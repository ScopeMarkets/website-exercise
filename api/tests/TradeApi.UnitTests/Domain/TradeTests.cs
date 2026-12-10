using TradeApi.Domain;

namespace TradeApi.UnitTests.Domain;

public class TradeTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 9, 12, 0, 0, TimeSpan.Zero);

    [Fact]
    public void Open_CreatesOpenTradeWithGivenValues()
    {
        var trade = Trade.Open("EURUSD", TradeSide.Sell, 1500m, 1.0825m, Now);

        Assert.NotEqual(Guid.Empty, trade.Id);
        Assert.Equal(
            ("EURUSD", TradeSide.Sell, 1500m, 1.0825m, TradeStatus.Open, Now),
            (trade.Symbol, trade.Side, trade.Quantity, trade.Price, trade.Status, trade.CreatedAt));
    }

    [Fact]
    public void Open_GivesEachTradeItsOwnId()
    {
        var first = Trade.Open("EURUSD", TradeSide.Buy, 1m, 1m, Now);
        var second = Trade.Open("EURUSD", TradeSide.Buy, 1m, 1m, Now);

        Assert.NotEqual(first.Id, second.Id);
    }

    [Fact]
    public void Close_OpenTrade_ReturnsClosedCopyAndLeavesOriginalOpen()
    {
        var open = Trade.Open("EURUSD", TradeSide.Buy, 1m, 1m, Now);

        var closed = open.Close();

        Assert.Equal(TradeStatus.Closed, closed.Status);
        Assert.Equal(
            (open.Id, open.Symbol, open.Side, open.Quantity, open.Price, open.CreatedAt),
            (closed.Id, closed.Symbol, closed.Side, closed.Quantity, closed.Price, closed.CreatedAt));
        Assert.Equal(TradeStatus.Open, open.Status);
        Assert.NotSame(open, closed);
    }

    [Fact]
    public void Close_ClosedTrade_Throws()
    {
        var closed = Trade.Open("EURUSD", TradeSide.Buy, 1m, 1m, Now).Close();

        Assert.Throws<InvalidOperationException>(closed.Close);
    }
}
