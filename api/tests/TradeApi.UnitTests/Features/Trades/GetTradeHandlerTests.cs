using TradeApi.Application.Common;
using TradeApi.Application.Features.Trades;
using TradeApi.Application.Features.Trades.GetTrade;
using TradeApi.Domain;
using TradeApi.UnitTests.Fakes;

namespace TradeApi.UnitTests.Features.Trades;

public class GetTradeHandlerTests
{
    private static readonly Trade Existing = Trade.Open("XAUUSD", TradeSide.Sell, 2m, 2350.5m, DateTimeOffset.UnixEpoch);

    private readonly GetTradeHandler _handler = new(new FakeTradeStore(Existing));

    [Fact]
    public void Handle_ExistingId_SucceedsWithMappedTrade()
    {
        var result = _handler.Handle(Existing.Id);

        Assert.True(result.IsSuccess);
        Assert.Equal(TradeResponse.FromDomain(Existing), result.Value);
    }

    [Fact]
    public void Handle_UnknownId_FailsWithNotFound()
    {
        var id = Guid.NewGuid();

        var result = _handler.Handle(id);

        Assert.False(result.IsSuccess);
        Assert.Equal(ErrorType.NotFound, result.Error?.Type);
        Assert.Equal("Trade.NotFound", result.Error?.Code);
        Assert.Contains(id.ToString(), result.Error?.Description);
    }
}
