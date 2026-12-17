using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

namespace TradeApi.Tests.Infrastructure;

/// <summary>
/// Base class for endpoint tests. Runs the real application in memory and talks to it over HTTP,
/// so routing, JSON handling and status codes are all covered.
/// </summary>
/// <remarks>
/// xUnit creates a new instance of the test class for every test, so every test gets its own
/// application and its own trades. Tests can add or close trades without affecting each other.
/// </remarks>
public abstract class ApiTest : IDisposable
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    private readonly WebApplicationFactory<Program> _factory = new();

    protected ApiTest() => Client = _factory.CreateClient();

    protected HttpClient Client { get; }

    /// <summary>Cancels pending requests when the test run is stopped.</summary>
    protected static CancellationToken CancellationToken => TestContext.Current.CancellationToken;

    /// <summary>Starts a separate application that holds only the given trades instead of the seed data.</summary>
    protected HttpClient CreateClientWith(params Trade[] trades) =>
        CreateClientWith(services => services.AddSingleton(new TradeStore(trades)));

    /// <summary>Starts a separate application with some of its services replaced.</summary>
    protected HttpClient CreateClientWith(Action<IServiceCollection> replaceServices) =>
        _factory.WithWebHostBuilder(host => host.ConfigureTestServices(replaceServices)).CreateClient();

    protected static async Task<IReadOnlyList<Trade>> GetTradesAsync(HttpClient client)
    {
        var response = await client.GetAsync("/api/trades", CancellationToken);
        response.EnsureSuccessStatusCode();
        return await ReadAsync<Trade[]>(response);
    }

    protected static async Task<T> ReadAsync<T>(HttpResponseMessage response)
    {
        var body = await response.Content.ReadFromJsonAsync<T>(JsonOptions, CancellationToken);
        Assert.NotNull(body);
        return body;
    }

    /// <summary>
    /// Every error must have the same shape (RFC 7807 problem details) and must not expose internals.
    /// </summary>
    protected static async Task<JsonElement> AssertProblemAsync(HttpResponseMessage response, HttpStatusCode expected)
    {
        Assert.Equal(expected, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);

        var problem = await ReadAsync<JsonElement>(response);
        Assert.Equal((int)expected, problem.GetProperty("status").GetInt32());
        Assert.False(string.IsNullOrWhiteSpace(problem.GetProperty("title").GetString()));
        Assert.DoesNotContain("Exception", problem.GetRawText());
        return problem;
    }

    /// <summary>
    /// Checks that the endpoint itself reported the missing trade. An unknown route answers 404
    /// in the same format, but only the endpoint explains what was not found.
    /// </summary>
    protected static async Task AssertTradeNotFoundAsync(HttpResponseMessage response)
    {
        var problem = await AssertProblemAsync(response, HttpStatusCode.NotFound);
        Assert.True(problem.TryGetProperty("detail", out var detail), "The 404 did not come from the endpoint.");
        Assert.Equal("The trade was not found.", detail.GetString());
    }

    protected static Trade NewTrade(TradeStatus status = TradeStatus.Open) =>
        new(Guid.NewGuid(), "EURUSD", TradeSide.Buy, 1000m, 1.05m, status,
            new DateTimeOffset(2025, 1, 31, 10, 0, 0, TimeSpan.Zero));

    public void Dispose()
    {
        Client.Dispose();
        _factory.Dispose();
        GC.SuppressFinalize(this);
    }
}
