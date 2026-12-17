using System.Diagnostics.CodeAnalysis;

namespace TradeApi;

/// <remarks>All fields are nullable, so a missing value is reported as an error for that field.</remarks>
public record CreateTradeRequest(string? Symbol, string? Side, decimal? Quantity, decimal? Price)
{
    private const int MaxSymbolLength = 20;

    /// <summary>
    /// Checks the request and turns it into a new open trade.
    /// Errors are keyed by JSON field name, so the client can show each one next to its field.
    /// </summary>
    public bool TryCreateTrade([NotNullWhen(true)] out Trade? trade, out Dictionary<string, string[]> errors)
    {
        errors = [];
        trade = null;

        var symbol = Symbol?.Trim().ToUpperInvariant() ?? "";
        if (symbol.Length == 0) errors["symbol"] = ["Symbol is required."];
        else if (symbol.Length > MaxSymbolLength) errors["symbol"] = [$"Symbol must be at most {MaxSymbolLength} characters long."];

        // Not Enum.TryParse: it also accepts numbers and lists, such as "7" or "Buy,Sell".
        TradeSide? side = Side switch { "Buy" => TradeSide.Buy, "Sell" => TradeSide.Sell, _ => null };
        if (side is null) errors["side"] = ["Side must be Buy or Sell."];

        if (Quantity is not > 0) errors["quantity"] = ["Quantity must be greater than 0."];
        if (Price is not > 0) errors["price"] = ["Price must be greater than 0."];

        if (errors.Count > 0) return false;

        trade = new Trade(Guid.NewGuid(), symbol, side!.Value, Quantity!.Value, Price!.Value, TradeStatus.Open, DateTimeOffset.UtcNow);
        return true;
    }
}
