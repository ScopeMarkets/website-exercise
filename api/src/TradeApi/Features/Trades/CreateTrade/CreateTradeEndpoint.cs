using Microsoft.AspNetCore.Http.HttpResults;
using TradeApi.Application.Features.Trades;
using TradeApi.Application.Features.Trades.CreateTrade;
using TradeApi.Features.Trades.GetTrade;
using TradeApi.Http;

namespace TradeApi.Features.Trades.CreateTrade;

/// <summary>HTTP endpoint for creating trades.</summary>
public static class CreateTradeEndpoint
{
    /// <summary>Maps <c>POST /</c> on the group: 201 with the trade and its <c>Location</c>,
    /// or 400 validation problem details.</summary>
    /// <remarks>Bodies that are not valid JSON for <see cref="CreateTradeRequest"/> are rejected with 400
    /// before the handler runs.</remarks>
    /// <param name="group">The <c>/api/trades</c> route group.</param>
    public static void MapCreateTrade(this RouteGroupBuilder group) =>
        group.MapPost(string.Empty, Handle)
            .WithName("CreateTrade")
            .ProducesValidationProblem();

    private static Results<CreatedAtRoute<TradeResponse>, ProblemHttpResult> Handle(
        CreateTradeRequest request, ICreateTradeHandler handler) =>
        handler.Handle(request).Match<Results<CreatedAtRoute<TradeResponse>, ProblemHttpResult>>(
            trade => TypedResults.CreatedAtRoute(trade, GetTradeEndpoint.RouteName, new { id = trade.Id }),
            error => error.ToProblem());
}
