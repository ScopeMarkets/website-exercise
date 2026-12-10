namespace TradeApi.Features.Health;

/// <summary>Body of the health check response.</summary>
/// <param name="Status">Always <c>ok</c> while the API is running.</param>
public record HealthResponse(string Status);
