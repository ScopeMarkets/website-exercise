using TradeApi.Domain;

namespace TradeApi.Application.Features.Trades;

/// <summary>API representation of a trade.</summary>
/// <param name="Id">Unique identifier.</param>
/// <param name="Symbol">Instrument symbol, e.g. <c>EURUSD</c>.</param>
/// <param name="Side">Buy or sell.</param>
/// <param name="Quantity">Traded amount.</param>
/// <param name="Price">Price per unit.</param>
/// <param name="Status">Open or closed.</param>
/// <param name="CreatedAt">When the trade was created.</param>
public record TradeResponse(
    Guid Id,
    string Symbol,
    TradeSide Side,
    decimal Quantity,
    decimal Price,
    TradeStatus Status,
    DateTimeOffset CreatedAt)
{
    /// <summary>Maps a domain trade to its API representation.</summary>
    /// <param name="trade">The trade to map.</param>
    public static TradeResponse FromDomain(Trade trade) =>
        new(trade.Id, trade.Symbol, trade.Side, trade.Quantity, trade.Price, trade.Status, trade.CreatedAt);
}
