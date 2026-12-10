using TradeApi.Application.Common;
using TradeApi.Application.Features.Trades.CreateTrade;
using TradeApi.Domain;
using TradeApi.UnitTests.Fakes;

namespace TradeApi.UnitTests.Features.Trades;

public class CreateTradeHandlerTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 9, 12, 0, 0, TimeSpan.Zero);

    private readonly FakeTradeStore _store = new();
    private readonly CreateTradeHandler _handler;

    public CreateTradeHandlerTests()
    {
        _handler = new CreateTradeHandler(new CreateTradeRequestValidator(), _store, new FixedTimeProvider(Now));
    }

    [Fact]
    public void Handle_ValidRequest_StoresOpenTradeAndReturnsIt()
    {
        var result = _handler.Handle(new CreateTradeRequest("EURUSD", TradeSide.Sell, 1500m, 1.0825m));

        Assert.True(result.IsSuccess);
        var stored = Assert.Single(_store.GetAll());
        Assert.NotEqual(Guid.Empty, stored.Id);
        Assert.Equal(
            ("EURUSD", TradeSide.Sell, 1500m, 1.0825m, TradeStatus.Open, Now),
            (stored.Symbol, stored.Side, stored.Quantity, stored.Price, stored.Status, stored.CreatedAt));
        Assert.Equal(stored.Id, result.Value.Id);
    }

    [Fact]
    public void Handle_TwoRequests_GetDistinctIds()
    {
        var request = new CreateTradeRequest("EURUSD", TradeSide.Buy, 1m, 1m);

        var first = _handler.Handle(request).Value;
        var second = _handler.Handle(request).Value;

        Assert.NotEqual(first.Id, second.Id);
        Assert.Equal(2, _store.GetAll().Count);
    }

    [Fact]
    public void Handle_InvalidRequest_FailsWithFieldErrorsAndStoresNothing()
    {
        var result = _handler.Handle(new CreateTradeRequest("EURUSD", TradeSide.Buy, 0m, null));

        Assert.False(result.IsSuccess);
        Assert.Equal(ErrorType.Validation, result.Error?.Type);
        Assert.Equal("Trade.Invalid", result.Error?.Code);
        Assert.Equal(["Price", "Quantity"], result.Error?.FieldErrors.Keys.Order());
        Assert.Empty(_store.GetAll());
    }
}
