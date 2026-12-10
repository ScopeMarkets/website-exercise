using Microsoft.AspNetCore.Http.HttpResults;
using TradeApi.Application.Features.Trades;
using TradeApi.Application.Features.Trades.GetTrade;
using TradeApi.Http;

namespace TradeApi.Features.Trades.GetTrade;

/// <summary>HTTP endpoint for getting one trade.</summary>
public static class GetTradeEndpoint
{
    /// <summary>Route name, used to build links to a trade.</summary>
    public const string RouteName = "GetTrade";

    /// <summary>Maps <c>GET /{id}</c> on the group: 200 with the trade, or 404 problem details.</summary>
    /// <remarks>Ids that are not GUIDs do not match the route and get the standard 404 problem response.</remarks>
    /// <param name="group">The <c>/api/trades</c> route group.</param>
    public static void MapGetTrade(this RouteGroupBuilder group) =>
        group.MapGet("/{id:guid}", Handle)
            .WithName(RouteName)
            .ProducesProblem(StatusCodes.Status404NotFound);

    private static Results<Ok<TradeResponse>, ProblemHttpResult> Handle(Guid id, IGetTradeHandler handler) =>
        handler.Handle(id).Match<Results<Ok<TradeResponse>, ProblemHttpResult>>(
            trade => TypedResults.Ok(trade),
            error => error.ToProblem());
}
