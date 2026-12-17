using System.Globalization;
using System.Net;
using System.Text.Json;
using TradeApi.Tests.Infrastructure;

namespace TradeApi.Tests.Endpoints;

public class ListTradesTests : ApiTest
{
    [Fact]
    public async Task Returns_all_trades()
    {
        var trades = await GetTradesAsync(Client);

        Assert.Equal(SeedData.Create().Count, trades.Count);
        Assert.Equal(trades.Count, trades.Select(t => t.Id).Distinct().Count());
    }

    // Reads raw JSON on purpose: deserializing into Trade would hide a renamed field
    // or an enum sent as a number, and either of those breaks the web client.
    [Fact]
    public async Task Returns_trades_in_the_format_the_web_client_expects()
    {
        var response = await Client.GetAsync("/api/trades", CancellationToken);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("application/json", response.Content.Headers.ContentType?.MediaType);

        var body = await ReadAsync<JsonElement>(response);
        Assert.NotEqual(0, body.GetArrayLength());
        Assert.All(body.EnumerateArray(), trade =>
        {
            Assert.True(trade.GetProperty("id").TryGetGuid(out _));
            Assert.False(string.IsNullOrWhiteSpace(trade.GetProperty("symbol").GetString()));
            Assert.Contains(trade.GetProperty("side").GetString(), new[] { "Buy", "Sell" });
            Assert.True(trade.GetProperty("quantity").GetDecimal() > 0);
            Assert.True(trade.GetProperty("price").GetDecimal() > 0);
            Assert.Contains(trade.GetProperty("status").GetString(), new[] { "Open", "Closed" });
            Assert.True(trade.GetProperty("createdAt").TryGetDateTimeOffset(out _));
        });
    }

    // The trades are stored out of order and span a month end, so the test fails if the list
    // is not sorted, is sorted by date only, or is sorted by the date as text.
    [Fact]
    public async Task Returns_newest_trades_first()
    {
        var middle = TradeCreatedAt("2025-02-01T09:00:00Z");
        var oldest = TradeCreatedAt("2025-01-31T10:00:00Z");
        var newest = TradeCreatedAt("2025-02-01T15:00:00Z");

        var trades = await GetTradesAsync(CreateClientWith(middle, oldest, newest));

        Assert.Equal([newest, middle, oldest], trades);
    }

    // Trades change quickly, and a stale status would show a closed trade as open.
    [Fact]
    public async Task Response_must_not_be_cached()
    {
        var response = await Client.GetAsync("/api/trades", CancellationToken);

        Assert.True(response.Headers.CacheControl?.NoStore);
    }

    private static Trade TradeCreatedAt(string createdAt) =>
        new(Guid.NewGuid(), "EURUSD", TradeSide.Buy, 1000m, 1.05m, TradeStatus.Open,
            DateTimeOffset.Parse(createdAt, CultureInfo.InvariantCulture));
}
