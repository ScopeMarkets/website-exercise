using System.Diagnostics.CodeAnalysis;
using TradeApi.Application.Abstractions;
using TradeApi.Domain;

namespace TradeApi.UnitTests.Fakes;

/// <summary>Minimal in-test store: returns exactly the trades it holds, in insertion order.</summary>
public sealed class FakeTradeStore(params Trade[] trades) : ITradeStore
{
    private readonly List<Trade> _trades = [.. trades];

    /// <inheritdoc />
    public IReadOnlyCollection<Trade> GetAll() => _trades;

    /// <inheritdoc />
    public bool TryGet(Guid id, [NotNullWhen(true)] out Trade? trade)
    {
        trade = _trades.Find(candidate => candidate.Id == id);
        return trade is not null;
    }

    /// <inheritdoc />
    public void Add(Trade trade) => _trades.Add(trade);

    /// <summary>Replaces the stored trade with the same id as <paramref name="trade"/>.</summary>
    /// <param name="trade">The replacement.</param>
    public void Replace(Trade trade) => _trades[_trades.FindIndex(candidate => candidate.Id == trade.Id)] = trade;

    /// <inheritdoc />
    public bool TryClose(Guid id, [NotNullWhen(true)] out Trade? closed)
    {
        var index = _trades.FindIndex(candidate => candidate.Id == id);
        closed = index >= 0 && _trades[index].Status == TradeStatus.Open ? _trades[index].Close() : null;
        if (closed is not null)
        {
            _trades[index] = closed;
        }

        return closed is not null;
    }
}
