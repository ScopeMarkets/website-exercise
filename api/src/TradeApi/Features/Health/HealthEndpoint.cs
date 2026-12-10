using Microsoft.AspNetCore.Http.HttpResults;

namespace TradeApi.Features.Health;

/// <summary>Liveness check endpoint.</summary>
public static class HealthEndpoint
{
    /// <summary>Maps <c>GET /api/health</c>, which returns <c>{ "status": "ok" }</c>.</summary>
    /// <param name="endpoints">Route builder to add the endpoint to.</param>
    public static void MapHealthEndpoint(this IEndpointRouteBuilder endpoints) =>
        endpoints.MapGet("/api/health", Handle).WithName("Health").WithTags("Health");

    private static Ok<HealthResponse> Handle() => TypedResults.Ok(new HealthResponse("ok"));
}
