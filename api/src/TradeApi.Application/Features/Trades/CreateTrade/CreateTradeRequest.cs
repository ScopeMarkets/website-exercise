using TradeApi.Domain;

namespace TradeApi.Application.Features.Trades.CreateTrade;

/// <summary>Body of a create-trade request, as received. Every field is optional here so that missing
/// values are reported by <see cref="CreateTradeRequestValidator"/> instead of defaulting.</summary>
/// <param name="Symbol">Instrument symbol, e.g. <c>EURUSD</c>.</param>
/// <param name="Side">Buy or sell.</param>
/// <param name="Quantity">Traded amount; must be positive.</param>
/// <param name="Price">Price per unit; must be positive.</param>
public sealed record CreateTradeRequest(string? Symbol, TradeSide? Side, decimal? Quantity, decimal? Price);
