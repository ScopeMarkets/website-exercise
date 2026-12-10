using TradeApi.Application.Features.Trades.ListTrades;
using TradeApi.Domain;
using TradeApi.UnitTests.Fakes;

namespace TradeApi.UnitTests.Features.Trades;

public class ListTradesHandlerTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 9, 12, 0, 0, TimeSpan.Zero);

    [Fact]
    public void Handle_OrdersNewestFirst_AcrossDaysAndMonths()
    {
        var newYear = OpenTrade(Now.AddDays(24));         // 02/01/2027
        var newYearsEve = OpenTrade(Now.AddDays(22));     // 31/12/2026
        var morning = OpenTrade(Now.AddHours(-6));        // 09/12/2026 06:00
        var noon = OpenTrade(Now);                        // 09/12/2026 12:00
        var handler = new ListTradesHandler(new FakeTradeStore(morning, newYearsEve, noon, newYear));

        var result = handler.Handle();

        Assert.Equal([newYear.Id, newYearsEve.Id, noon.Id, morning.Id], result.Select(t => t.Id));
    }

    [Fact]
    public void Handle_BreaksTimestampTiesById()
    {
        Trade[] trades = [OpenTrade(Now), OpenTrade(Now), OpenTrade(Now)];
        var handler = new ListTradesHandler(new FakeTradeStore(trades));

        var result = handler.Handle();

        Assert.Equal(trades.Select(t => t.Id).Order(), result.Select(t => t.Id));
    }

    [Fact]
    public void Handle_MapsAllFields()
    {
        var trade = Trade.Open("EURUSD", TradeSide.Sell, 1500m, 1.0825m, Now).Close();
        var handler = new ListTradesHandler(new FakeTradeStore(trade));

        var response = Assert.Single(handler.Handle());

        Assert.Equal(
            (trade.Id, trade.Symbol, trade.Side, trade.Quantity, trade.Price, trade.Status, trade.CreatedAt),
            (response.Id, response.Symbol, response.Side, response.Quantity, response.Price, response.Status, response.CreatedAt));
    }

    private static Trade OpenTrade(DateTimeOffset createdAt) =>
        Trade.Open("EURUSD", TradeSide.Buy, 1000m, 1.1m, createdAt);
}
