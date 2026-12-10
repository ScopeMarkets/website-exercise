using System.Collections.ObjectModel;

namespace TradeApi.Application.Common;

/// <summary>Expected failure of a use case. Created by <see cref="Validation"/>, <see cref="NotFound"/>
/// or <see cref="Conflict"/>.</summary>
public sealed class ResultError
{
    private ResultError(
        ErrorType type, string code, string description, IReadOnlyDictionary<string, string[]> fieldErrors)
    {
        Type = type;
        Code = code;
        Description = description;
        FieldErrors = fieldErrors;
    }

    /// <summary>Category, used by the host to pick the HTTP status.</summary>
    public ErrorType Type { get; }

    /// <summary>Stable machine-readable code, e.g. <c>Trade.NotFound</c>.</summary>
    public string Code { get; }

    /// <summary>Human-readable explanation.</summary>
    public string Description { get; }

    /// <summary>Messages per invalid request field, keyed by property name; empty unless
    /// <see cref="Type"/> is <see cref="ErrorType.Validation"/>.</summary>
    public IReadOnlyDictionary<string, string[]> FieldErrors { get; }

    /// <summary>Creates an error of type <see cref="ErrorType.Validation"/>.</summary>
    /// <param name="code">Stable machine-readable code.</param>
    /// <param name="description">Human-readable explanation.</param>
    /// <param name="fieldErrors">Messages per invalid field.</param>
    public static ResultError Validation(
        string code, string description, IReadOnlyDictionary<string, string[]> fieldErrors) =>
        new(ErrorType.Validation, code, description, fieldErrors);

    /// <summary>Creates an error of type <see cref="ErrorType.NotFound"/>.</summary>
    /// <param name="code">Stable machine-readable code.</param>
    /// <param name="description">Human-readable explanation.</param>
    public static ResultError NotFound(string code, string description) =>
        new(ErrorType.NotFound, code, description, ReadOnlyDictionary<string, string[]>.Empty);

    /// <summary>Creates an error of type <see cref="ErrorType.Conflict"/>.</summary>
    /// <param name="code">Stable machine-readable code.</param>
    /// <param name="description">Human-readable explanation.</param>
    public static ResultError Conflict(string code, string description) =>
        new(ErrorType.Conflict, code, description, ReadOnlyDictionary<string, string[]>.Empty);
}
