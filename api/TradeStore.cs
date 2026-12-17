namespace TradeApi;

/// <summary>Holds the trades in memory.</summary>
/// <remarks>Requests run in parallel, so every operation takes the lock, reads included.</remarks>
public class TradeStore
{
    private readonly object _lock = new();
    private readonly Dictionary<Guid, Trade> _trades;

    public TradeStore(IEnumerable<Trade> trades) => _trades = trades.ToDictionary(t => t.Id);

    /// <summary>Returns a copy, so callers never work with the store's own collection.</summary>
    public IReadOnlyList<Trade> GetAll()
    {
        lock (_lock)
        {
            return _trades.Values.ToArray();
        }
    }

    public Trade? Find(Guid id)
    {
        lock (_lock)
        {
            return _trades.GetValueOrDefault(id);
        }
    }

    public void Add(Trade trade)
    {
        lock (_lock)
        {
            _trades.Add(trade.Id, trade);
        }
    }

    /// <summary>
    /// Checks the status and closes the trade as one step: when two requests close the same trade
    /// at the same time, exactly one of them gets <see cref="CloseResult.Closed"/>.
    /// </summary>
    public CloseResult Close(Guid id)
    {
        lock (_lock)
        {
            if (!_trades.TryGetValue(id, out var trade)) return CloseResult.NotFound;
            if (trade.Status == TradeStatus.Closed) return CloseResult.AlreadyClosed;

            _trades[id] = trade with { Status = TradeStatus.Closed };
            return CloseResult.Closed;
        }
    }
}
