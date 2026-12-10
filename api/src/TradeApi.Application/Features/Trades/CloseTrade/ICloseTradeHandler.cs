using TradeApi.Application.Common;

namespace TradeApi.Application.Features.Trades.CloseTrade;

/// <summary>Closes an open trade.</summary>
public interface ICloseTradeHandler
{
    /// <summary>Closes the trade with the given id.</summary>
    /// <param name="id">Id of the trade.</param>
    /// <returns>The closed trade; a <see cref="ErrorType.NotFound"/> error if it does not exist;
    /// a <see cref="ErrorType.Conflict"/> error if it is already closed.</returns>
    Result<TradeResponse> Handle(Guid id);
}
