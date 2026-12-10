using TradeApi.Application.Abstractions;

namespace TradeApi.Application.Features.Trades.ListTrades;

/// <summary>Lists trades from the <see cref="ITradeStore"/>.</summary>
/// <param name="store">Source of the trades.</param>
public sealed class ListTradesHandler(ITradeStore store) : IListTradesHandler
{
    /// <inheritdoc />
    /// <remarks>Id breaks timestamp ties, keeping the order deterministic.</remarks>
    public IReadOnlyList<TradeResponse> Handle() =>
    [
        .. store.GetAll()
            .OrderByDescending(trade => trade.CreatedAt)
            .ThenBy(trade => trade.Id)
            .Select(TradeResponse.FromDomain),
    ];
}
