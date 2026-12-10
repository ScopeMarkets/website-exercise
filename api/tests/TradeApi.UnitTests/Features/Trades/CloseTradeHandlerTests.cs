using TradeApi.Application.Common;
using TradeApi.Application.Features.Trades;
using TradeApi.Application.Features.Trades.CloseTrade;
using TradeApi.Domain;
using TradeApi.UnitTests.Fakes;

namespace TradeApi.UnitTests.Features.Trades;

public class CloseTradeHandlerTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 9, 12, 0, 0, TimeSpan.Zero);

    private readonly Trade _open = Trade.Open("EURUSD", TradeSide.Buy, 1m, 1m, Now);
    private readonly FakeTradeStore _store;
    private readonly CloseTradeHandler _handler;

    public CloseTradeHandlerTests()
    {
        _store = new FakeTradeStore(_open);
        _handler = new CloseTradeHandler(_store);
    }

    [Fact]
    public void Handle_OpenTrade_ClosesStoredTradeAndReturnsIt()
    {
        var result = _handler.Handle(_open.Id);

        Assert.True(result.IsSuccess);
        Assert.Equal(TradeStatus.Closed, result.Value.Status);
        Assert.True(_store.TryGet(_open.Id, out var stored));
        Assert.Equal(TradeStatus.Closed, stored.Status);
        Assert.Equal(result.Value, TradeResponse.FromDomain(stored));
    }

    [Fact]
    public void Handle_ClosedTrade_FailsWithConflict()
    {
        _store.Replace(_open.Close());

        var result = _handler.Handle(_open.Id);

        Assert.Equal(ErrorType.Conflict, result.Error?.Type);
        Assert.Equal("Trade.AlreadyClosed", result.Error?.Code);
    }

    [Fact]
    public void Handle_UnknownId_FailsWithNotFound()
    {
        var result = _handler.Handle(Guid.NewGuid());

        Assert.Equal(ErrorType.NotFound, result.Error?.Type);
    }

}
