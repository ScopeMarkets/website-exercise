using Microsoft.AspNetCore.Http.HttpResults;
using TradeApi.Application.Features.Trades;
using TradeApi.Application.Features.Trades.ListTrades;

namespace TradeApi.Features.Trades.ListTrades;

/// <summary>HTTP endpoint for listing trades.</summary>
public static class ListTradesEndpoint
{
    /// <summary>Maps <c>GET /</c> on the group: 200 with all trades, newest first.</summary>
    /// <param name="group">The <c>/api/trades</c> route group.</param>
    public static void MapListTrades(this RouteGroupBuilder group) =>
        group.MapGet(string.Empty, Handle).WithName("ListTrades");

    private static Ok<IReadOnlyList<TradeResponse>> Handle(IListTradesHandler handler) =>
        TypedResults.Ok(handler.Handle());
}
