using TradeApi.Features.Trades.CloseTrade;
using TradeApi.Features.Trades.CreateTrade;
using TradeApi.Features.Trades.GetTrade;
using TradeApi.Features.Trades.ListTrades;

namespace TradeApi.Features.Trades;

/// <summary>Wires every trade use case (slice) into the <c>/api/trades</c> route group.</summary>
public static class TradesEndpoints
{
    /// <summary>Maps all trade endpoints under <c>/api/trades</c>.</summary>
    /// <param name="endpoints">Route builder to add the group to.</param>
    public static void MapTradesEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/trades").WithTags("Trades");

        group.MapListTrades();
        group.MapGetTrade();
        group.MapCreateTrade();
        group.MapCloseTrade();
    }
}
