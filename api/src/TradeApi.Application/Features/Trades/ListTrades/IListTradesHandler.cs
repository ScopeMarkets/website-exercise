namespace TradeApi.Application.Features.Trades.ListTrades;

/// <summary>Lists all trades.</summary>
public interface IListTradesHandler
{
    /// <summary>Returns all trades, newest first.</summary>
    IReadOnlyList<TradeResponse> Handle();
}
