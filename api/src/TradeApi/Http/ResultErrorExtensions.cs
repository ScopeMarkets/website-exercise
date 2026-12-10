using System.Text.Json;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using TradeApi.Application.Common;

namespace TradeApi.Http;

/// <summary>Maps use-case errors to RFC 7807 problem responses.</summary>
public static class ResultErrorExtensions
{
    /// <summary>Creates a problem response with the status for the error type and the error code as <c>code</c>.
    /// Validation errors also list their field errors under <c>errors</c>, keyed by camelCase JSON field name.</summary>
    /// <param name="error">The use-case error.</param>
    /// <exception cref="ArgumentOutOfRangeException">The error type has no HTTP status mapped.</exception>
    public static ProblemHttpResult ToProblem(this ResultError error)
    {
        var problem = error.Type == ErrorType.Validation
            ? new HttpValidationProblemDetails(error.FieldErrors.ToDictionary(
                field => JsonNamingPolicy.CamelCase.ConvertName(field.Key), field => field.Value))
            : new ProblemDetails();
        problem.Status = ToStatusCode(error.Type);
        problem.Detail = error.Description;
        problem.Extensions["code"] = error.Code;
        return TypedResults.Problem(problem);
    }

    private static int ToStatusCode(ErrorType type) => type switch
    {
        ErrorType.Validation => StatusCodes.Status400BadRequest,
        ErrorType.NotFound => StatusCodes.Status404NotFound,
        ErrorType.Conflict => StatusCodes.Status409Conflict,
        _ => throw new ArgumentOutOfRangeException(nameof(type), type, "Unmapped error type."),
    };
}
