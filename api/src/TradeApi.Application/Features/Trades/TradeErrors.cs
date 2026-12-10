using TradeApi.Application.Common;

namespace TradeApi.Application.Features.Trades;

/// <summary>Errors returned by trade use cases.</summary>
public static class TradeErrors
{
    /// <summary>The request has invalid fields.</summary>
    /// <param name="fieldErrors">Messages per invalid field.</param>
    public static ResultError Invalid(IReadOnlyDictionary<string, string[]> fieldErrors) =>
        ResultError.Validation("Trade.Invalid", "One or more fields are invalid.", fieldErrors);

    /// <summary>No trade has the given id.</summary>
    /// <param name="id">The id that was looked up.</param>
    public static ResultError NotFound(Guid id) => ResultError.NotFound("Trade.NotFound", $"No trade with id '{id}' exists.");

    /// <summary>The trade cannot be closed because it is already closed.</summary>
    /// <param name="id">Id of the trade.</param>
    public static ResultError AlreadyClosed(Guid id) =>
        ResultError.Conflict("Trade.AlreadyClosed", $"Trade '{id}' is already closed.");
}
