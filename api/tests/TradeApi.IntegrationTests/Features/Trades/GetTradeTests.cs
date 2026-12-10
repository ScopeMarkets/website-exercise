using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
using TradeApi.Application.Features.Trades;
using TradeApi.IntegrationTests.Infrastructure;

namespace TradeApi.IntegrationTests.Features.Trades;

public class GetTradeTests : ApiTestBase
{
    [Fact]
    public async Task GetTrade_ExistingId_ReturnsTrade()
    {
        var trades = await Client.GetFromJsonAsync<TradeResponse[]>("/api/trades", Json);
        var expected = trades![3];

        var response = await Client.GetAsync($"/api/trades/{expected.Id}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(expected, await response.Content.ReadFromJsonAsync<TradeResponse>(Json));
    }

    [Fact]
    public async Task GetTrade_UnknownId_ReturnsNotFoundProblem()
    {
        var id = Guid.NewGuid();

        var response = await Client.GetAsync($"/api/trades/{id}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>(Json);
        Assert.Equal(404, problem?.Status);
        Assert.Contains(id.ToString(), problem?.Detail);
        Assert.Equal("Trade.NotFound", problem?.Extensions["code"]?.ToString());
    }

    [Theory]
    [InlineData("not-a-guid")]
    [InlineData("123")]
    public async Task GetTrade_MalformedId_ReturnsNotFoundProblem(string id)
    {
        var response = await Client.GetAsync($"/api/trades/{id}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
    }
}
