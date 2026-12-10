using FluentValidation;
using TradeApi.Application.Abstractions;
using TradeApi.Application.Common;
using TradeApi.Domain;

namespace TradeApi.Application.Features.Trades.CreateTrade;

/// <summary>Creates trades in the <see cref="ITradeStore"/>.</summary>
/// <param name="validator">Validates the request.</param>
/// <param name="store">Where the trade is stored.</param>
/// <param name="timeProvider">Source of the creation time.</param>
public sealed class CreateTradeHandler(
    IValidator<CreateTradeRequest> validator, ITradeStore store, TimeProvider timeProvider) : ICreateTradeHandler
{
    /// <inheritdoc />
    /// <remarks>The trade is opened with the current UTC time as its creation time.</remarks>
    public Result<TradeResponse> Handle(CreateTradeRequest request)
    {
        var validation = validator.Validate(request);
        if (!validation.IsValid)
        {
            return Result.Failure<TradeResponse>(TradeErrors.Invalid(validation.ToDictionary().AsReadOnly()));
        }

        // The validator guarantees every field is set.
        var trade = Trade.Open(
            request.Symbol!,
            request.Side!.Value,
            request.Quantity!.Value,
            request.Price!.Value,
            timeProvider.GetUtcNow());
        store.Add(trade);
        return Result.Success(TradeResponse.FromDomain(trade));
    }
}
