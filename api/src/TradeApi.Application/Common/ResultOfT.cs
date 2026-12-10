namespace TradeApi.Application.Common;

/// <summary>Outcome of a use case: either a value or a <see cref="ResultError"/>. Create via <see cref="Result"/>.</summary>
/// <typeparam name="TValue">Type of the value on success.</typeparam>
public sealed class Result<TValue>
{
    private readonly TValue? _value;

    internal Result(TValue value) => _value = value;

    internal Result(ResultError error) => Error = error;

    /// <summary>The error of a failed result; <c>null</c> on success.</summary>
    public ResultError? Error { get; }

    /// <summary>Whether the use case succeeded.</summary>
    public bool IsSuccess => Error is null;

    /// <summary>The value of a successful result.</summary>
    /// <exception cref="InvalidOperationException">The result is a failure.</exception>
    public TValue Value => IsSuccess
        ? _value!
        : throw new InvalidOperationException($"Failed result has no value: {Error!.Code}.");

    /// <summary>Calls <paramref name="onSuccess"/> or <paramref name="onFailure"/>, depending on the outcome.</summary>
    /// <typeparam name="TOut">Type both branches return.</typeparam>
    /// <param name="onSuccess">Receives the value of a successful result.</param>
    /// <param name="onFailure">Receives the error of a failed result.</param>
    public TOut Match<TOut>(Func<TValue, TOut> onSuccess, Func<ResultError, TOut> onFailure) =>
        IsSuccess ? onSuccess(_value!) : onFailure(Error!);
}
