using System.Net;
using TradeApi.Tests.Infrastructure;

namespace TradeApi.Tests.Endpoints;

public class CloseTradeTests : ApiTest
{
    [Fact]
    public async Task Closes_an_open_trade_and_returns_it()
    {
        var trade = NewTrade();
        var client = CreateClientWith(trade);

        var response = await CloseAsync(client, trade.Id);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var closed = trade with { Status = TradeStatus.Closed };
        Assert.Equal(closed, await ReadAsync<Trade>(response));
        Assert.Equal([closed], await GetTradesAsync(client));
    }

    [Fact]
    public async Task Leaves_other_trades_open()
    {
        var trade = NewTrade();
        var other = NewTrade();
        var client = CreateClientWith(trade, other);

        var response = await CloseAsync(client, trade.Id);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains(other, await GetTradesAsync(client));
    }

    [Fact]
    public async Task Returns_409_when_the_trade_is_already_closed()
    {
        var trade = NewTrade(TradeStatus.Closed);
        var client = CreateClientWith(trade);

        var response = await CloseAsync(client, trade.Id);

        await AssertProblemAsync(response, HttpStatusCode.Conflict);
        Assert.Equal([trade], await GetTradesAsync(client));
    }

    [Fact]
    public async Task Returns_404_with_an_explanation_when_the_trade_does_not_exist()
    {
        var response = await CloseAsync(Client, Guid.NewGuid());

        await AssertTradeNotFoundAsync(response);
    }

    // An id that is not a GUID does not match the route, so it is a 404 and not a 400.
    [Fact]
    public async Task Returns_404_when_the_id_is_not_a_guid()
    {
        var response = await CloseAsync(Client, "not-an-id");

        await AssertProblemAsync(response, HttpStatusCode.NotFound);
    }

    // Repeated for many trades, because a race does not show up on every attempt.
    [Fact]
    public async Task Only_one_of_several_simultaneous_requests_closes_the_trade()
    {
        const int requests = 8;
        var trades = Enumerable.Range(0, 200).Select(_ => NewTrade()).ToArray();
        var client = CreateClientWith(trades);

        foreach (var trade in trades)
        {
            var responses = await Task.WhenAll(
                Enumerable.Range(0, requests).Select(_ => CloseAsync(client, trade.Id)));

            Assert.Equal(1, responses.Count(r => r.StatusCode == HttpStatusCode.OK));
            Assert.Equal(requests - 1, responses.Count(r => r.StatusCode == HttpStatusCode.Conflict));
        }
    }

    private static Task<HttpResponseMessage> CloseAsync(HttpClient client, object id) =>
        client.PatchAsync($"/api/trades/{id}/close", content: null, CancellationToken);
}
