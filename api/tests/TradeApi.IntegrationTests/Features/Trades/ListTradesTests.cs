using System.Net.Http.Json;
using TradeApi.Application.Features.Trades;
using TradeApi.IntegrationTests.Infrastructure;

namespace TradeApi.IntegrationTests.Features.Trades;

public class ListTradesTests : ApiTestBase
{
    [Fact]
    public async Task ListTrades_ReturnsSeededTrades()
    {
        var trades = await Client.GetFromJsonAsync<TradeResponse[]>("/api/trades", Json);

        Assert.NotNull(trades);
        Assert.Equal(10, trades.Length);
        Assert.All(trades, t => Assert.NotEqual(Guid.Empty, t.Id));
    }

    [Fact]
    public async Task ListTrades_IsOrderedNewestFirstByCreationTime()
    {
        var trades = await Client.GetFromJsonAsync<TradeResponse[]>("/api/trades", Json);

        Assert.NotNull(trades);
        var expected = trades.OrderByDescending(t => t.CreatedAt).Select(t => t.Id);
        Assert.Equal(expected, trades.Select(t => t.Id));
    }

    [Fact]
    public async Task ListTrades_SerializesEnumsAsStrings()
    {
        var body = await Client.GetStringAsync("/api/trades");

        Assert.Contains("\"side\":\"Buy\"", body);
        Assert.Contains("\"status\":\"Open\"", body);
    }
}
