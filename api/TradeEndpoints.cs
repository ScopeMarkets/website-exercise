using System.Diagnostics;

namespace TradeApi;

public static class TradeEndpoints
{
    public static void MapTradeEndpoints(this WebApplication app)
    {
        var trades = app.MapGroup("/api/trades");
        // Trades change quickly, and a stale status would show a closed trade as open.
        trades.AddEndpointFilter((context, next) =>
        {
            context.HttpContext.Response.Headers.CacheControl = "no-store";
            return next(context);
        });

        trades.MapGet("/", (TradeStore store) =>
            Results.Ok(store.GetAll().OrderByDescending(t => t.CreatedAt).ToArray()));

        trades.MapGet("/{id:guid}", (Guid id, TradeStore store) =>
            store.Find(id) is { } trade ? Results.Ok(trade) : TradeNotFound());

        trades.MapPost("/", (CreateTradeRequest request, TradeStore store) =>
        {
            if (!request.TryCreateTrade(out var trade, out var errors)) return Results.ValidationProblem(errors);

            store.Add(trade);
            return Results.Created($"/api/trades/{trade.Id}", trade);
        });

        trades.MapPatch("/{id:guid}/close", (Guid id, TradeStore store) => store.Close(id) switch
        {
            CloseResult.Closed => Results.Ok(store.Find(id)),
            CloseResult.AlreadyClosed => Results.Problem("The trade is already closed.", statusCode: StatusCodes.Status409Conflict),
            CloseResult.NotFound => TradeNotFound(),
            var result => throw new UnreachableException($"Unexpected close result: {result}.")
        });
    }

    // No id in the text: the web client shows it to people, who never see the ids.
    private static IResult TradeNotFound() =>
        Results.Problem("The trade was not found.", statusCode: StatusCodes.Status404NotFound);
}
