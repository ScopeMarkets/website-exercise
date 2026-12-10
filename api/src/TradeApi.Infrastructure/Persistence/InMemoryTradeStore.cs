using System.Collections.Concurrent;
using System.Diagnostics.CodeAnalysis;
using TradeApi.Application.Abstractions;
using TradeApi.Domain;

namespace TradeApi.Infrastructure.Persistence;

/// <summary>Thread-safe in-memory trade store.</summary>
/// <param name="seed">Trades the store starts with.</param>
public sealed class InMemoryTradeStore(IEnumerable<Trade> seed) : ITradeStore
{
    private readonly ConcurrentDictionary<Guid, Trade> _trades =
        new(seed.Select(trade => KeyValuePair.Create(trade.Id, trade)));

    /// <inheritdoc />
    public IReadOnlyCollection<Trade> GetAll() => [.. _trades.Values];

    /// <inheritdoc />
    public bool TryGet(Guid id, [NotNullWhen(true)] out Trade? trade) => _trades.TryGetValue(id, out trade);

    /// <inheritdoc />
    public void Add(Trade trade)
    {
        if (!_trades.TryAdd(trade.Id, trade))
        {
            throw new InvalidOperationException($"A trade with id '{trade.Id}' already exists.");
        }
    }

    /// <inheritdoc />
    /// <remarks>Compare-and-swap on the dictionary entry; repeats only if another thread changed the entry
    /// between the read and the swap.</remarks>
    public bool TryClose(Guid id, [NotNullWhen(true)] out Trade? closed)
    {
        while (_trades.TryGetValue(id, out var trade) && trade.Status == TradeStatus.Open)
        {
            closed = trade.Close();
            if (_trades.TryUpdate(id, closed, trade))
            {
                return true;
            }
        }

        closed = null;
        return false;
    }
}
