namespace TradeApi.Application.Common;

/// <summary>Factory methods for <see cref="Result{TValue}"/>.</summary>
public static class Result
{
    /// <summary>Creates a successful result holding <paramref name="value"/>.</summary>
    /// <param name="value">The outcome of the use case.</param>
    public static Result<TValue> Success<TValue>(TValue value) => new(value);

    /// <summary>Creates a failed result holding <paramref name="error"/>.</summary>
    /// <param name="error">Why the use case failed.</param>
    public static Result<TValue> Failure<TValue>(ResultError error) => new(error);
}
