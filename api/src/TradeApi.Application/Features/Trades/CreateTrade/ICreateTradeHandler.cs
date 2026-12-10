using TradeApi.Application.Common;

namespace TradeApi.Application.Features.Trades.CreateTrade;

/// <summary>Creates a new open trade.</summary>
public interface ICreateTradeHandler
{
    /// <summary>Validates the request and stores the new trade.</summary>
    /// <param name="request">The request as received.</param>
    /// <returns>The created trade, or a <see cref="ErrorType.Validation"/> error.</returns>
    Result<TradeResponse> Handle(CreateTradeRequest request);
}
