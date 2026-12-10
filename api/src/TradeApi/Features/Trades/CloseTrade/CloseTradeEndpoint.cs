using Microsoft.AspNetCore.Http.HttpResults;
using TradeApi.Application.Features.Trades;
using TradeApi.Application.Features.Trades.CloseTrade;
using TradeApi.Http;

namespace TradeApi.Features.Trades.CloseTrade;

/// <summary>HTTP endpoint for closing trades.</summary>
public static class CloseTradeEndpoint
{
    /// <summary>Maps <c>PATCH /{id}/close</c> on the group: 200 with the closed trade, 404 if it does not
    /// exist, or 409 if it is already closed.</summary>
    /// <remarks>Ids that are not GUIDs do not match the route and get the standard 404 problem response.</remarks>
    /// <param name="group">The <c>/api/trades</c> route group.</param>
    public static void MapCloseTrade(this RouteGroupBuilder group) =>
        group.MapPatch("/{id:guid}/close", Handle)
            .WithName("CloseTrade")
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict);

    private static Results<Ok<TradeResponse>, ProblemHttpResult> Handle(Guid id, ICloseTradeHandler handler) =>
        handler.Handle(id).Match<Results<Ok<TradeResponse>, ProblemHttpResult>>(
            trade => TypedResults.Ok(trade),
            error => error.ToProblem());
}
