using TradeApi.Application.Abstractions;
using TradeApi.Application.Common;

namespace TradeApi.Application.Features.Trades.CloseTrade;

/// <summary>Closes trades in the <see cref="ITradeStore"/>.</summary>
/// <param name="store">Where the trade is stored.</param>
public sealed class CloseTradeHandler(ITradeStore store) : ICloseTradeHandler
{
    /// <inheritdoc />
    /// <remarks>Closing is one atomic store operation; the trade is read only when closing fails,
    /// to tell an unknown id from an already closed trade.</remarks>
    public Result<TradeResponse> Handle(Guid id) =>
        store.TryClose(id, out var closed)
            ? Result.Success(TradeResponse.FromDomain(closed))
            : Result.Failure<TradeResponse>(
                store.TryGet(id, out _) ? TradeErrors.AlreadyClosed(id) : TradeErrors.NotFound(id));
}
