namespace TradeApi.Application.Common;

/// <summary>Category of a <see cref="ResultError"/>; the host maps it to an HTTP status.</summary>
public enum ErrorType
{
    /// <summary>The request is invalid; <see cref="ResultError.FieldErrors"/> says which fields and why.</summary>
    Validation,

    /// <summary>The requested resource does not exist.</summary>
    NotFound,

    /// <summary>The request conflicts with the current state of the resource.</summary>
    Conflict,
}
