using TradeApi.Application.Abstractions;
using TradeApi.Application.Common;

namespace TradeApi.Application.Features.Trades.GetTrade;

/// <summary>Gets trades from the <see cref="ITradeStore"/>.</summary>
/// <param name="store">Source of the trades.</param>
public sealed class GetTradeHandler(ITradeStore store) : IGetTradeHandler
{
    /// <inheritdoc />
    public Result<TradeResponse> Handle(Guid id) =>
        store.TryGet(id, out var trade)
            ? Result.Success(TradeResponse.FromDomain(trade))
            : Result.Failure<TradeResponse>(TradeErrors.NotFound(id));
}
