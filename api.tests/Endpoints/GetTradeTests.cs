using System.Net;
using TradeApi.Tests.Infrastructure;

namespace TradeApi.Tests.Endpoints;

public class GetTradeTests : ApiTest
{
    [Fact]
    public async Task Returns_the_trade_with_the_given_id()
    {
        var trade = NewTrade();
        var client = CreateClientWith(NewTrade(), trade, NewTrade());

        var response = await client.GetAsync($"/api/trades/{trade.Id}", CancellationToken);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(trade, await ReadAsync<Trade>(response));
    }

    [Fact]
    public async Task Response_must_not_be_cached()
    {
        var trade = NewTrade();

        var response = await CreateClientWith(trade).GetAsync($"/api/trades/{trade.Id}", CancellationToken);

        Assert.True(response.Headers.CacheControl?.NoStore);
    }

    [Fact]
    public async Task Returns_404_with_an_explanation_when_the_trade_does_not_exist()
    {
        var response = await Client.GetAsync($"/api/trades/{Guid.NewGuid()}", CancellationToken);

        await AssertTradeNotFoundAsync(response);
    }

    // An id that is not a GUID does not match the route, so it is a 404 and not a 400.
    [Fact]
    public async Task Returns_404_when_the_id_is_not_a_guid()
    {
        var response = await Client.GetAsync("/api/trades/not-an-id", CancellationToken);

        await AssertProblemAsync(response, HttpStatusCode.NotFound);
    }
}
