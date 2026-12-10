namespace TradeApi.Domain;

/// <summary>A trade on a financial instrument. Immutable: created only by <see cref="Open"/>; changed only by
/// <see cref="Close"/>, which returns a new instance. Equality is by reference, so a store can detect
/// whether an entry was replaced since it was read.</summary>
public sealed class Trade
{
    private Trade(
        Guid id,
        string symbol,
        TradeSide side,
        decimal quantity,
        decimal price,
        TradeStatus status,
        DateTimeOffset createdAt)
    {
        Id = id;
        Symbol = symbol;
        Side = side;
        Quantity = quantity;
        Price = price;
        Status = status;
        CreatedAt = createdAt;
    }

    /// <summary>Unique identifier, assigned by <see cref="Open"/>.</summary>
    public Guid Id { get; }

    /// <summary>Instrument symbol, e.g. <c>EURUSD</c>.</summary>
    public string Symbol { get; }

    /// <summary>Buy or sell.</summary>
    public TradeSide Side { get; }

    /// <summary>Traded amount.</summary>
    public decimal Quantity { get; }

    /// <summary>Price per unit.</summary>
    public decimal Price { get; }

    /// <summary>Open or closed.</summary>
    public TradeStatus Status { get; }

    /// <summary>When the trade was created.</summary>
    public DateTimeOffset CreatedAt { get; }

    /// <summary>Creates a new <see cref="TradeStatus.Open"/> trade with a fresh id.</summary>
    /// <param name="symbol">Instrument symbol.</param>
    /// <param name="side">Buy or sell.</param>
    /// <param name="quantity">Traded amount.</param>
    /// <param name="price">Price per unit.</param>
    /// <param name="createdAt">When the trade was created.</param>
    public static Trade Open(string symbol, TradeSide side, decimal quantity, decimal price, DateTimeOffset createdAt) =>
        new(Guid.NewGuid(), symbol, side, quantity, price, TradeStatus.Open, createdAt);

    /// <summary>Returns this trade with status <see cref="TradeStatus.Closed"/>.</summary>
    /// <exception cref="InvalidOperationException">The trade is already closed.</exception>
    public Trade Close() =>
        Status == TradeStatus.Closed
            ? throw new InvalidOperationException($"Trade '{Id}' is already closed.")
            : new Trade(Id, Symbol, Side, Quantity, Price, TradeStatus.Closed, CreatedAt);
}
