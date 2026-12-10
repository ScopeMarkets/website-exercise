using Microsoft.AspNetCore.Diagnostics;

namespace TradeApi.Http;

/// <summary>Returns problem details for requests that minimal API binding rejects,
/// e.g. a missing or malformed JSON body, with the status the binder chose (usually 400).</summary>
/// <param name="problemDetails">Writes the problem response.</param>
public sealed class BadRequestExceptionHandler(IProblemDetailsService problemDetails) : IExceptionHandler
{
    /// <inheritdoc />
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        if (exception is not BadHttpRequestException badRequest)
        {
            return false;
        }

        httpContext.Response.StatusCode = badRequest.StatusCode;
        return await problemDetails.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            ProblemDetails =
            {
                Status = badRequest.StatusCode,
                Detail = badRequest.StatusCode == StatusCodes.Status400BadRequest
                    ? "The request body is missing or is not valid JSON with the expected field types."
                    : null,
            },
        });
    }
}
