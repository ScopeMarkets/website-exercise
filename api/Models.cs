namespace TradeApi;

public record Trade(Guid Id, string Symbol, TradeSide Side, decimal Quantity, decimal Price, TradeStatus Status, DateTimeOffset CreatedAt);
