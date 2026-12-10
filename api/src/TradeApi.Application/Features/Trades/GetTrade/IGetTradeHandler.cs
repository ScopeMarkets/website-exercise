using TradeApi.Application.Common;

namespace TradeApi.Application.Features.Trades.GetTrade;

/// <summary>Gets a single trade by id.</summary>
public interface IGetTradeHandler
{
    /// <summary>Returns the trade with the given id.</summary>
    /// <param name="id">Id of the trade.</param>
    /// <returns>The trade, or a <see cref="ErrorType.NotFound"/> error if it does not exist.</returns>
    Result<TradeResponse> Handle(Guid id);
}
