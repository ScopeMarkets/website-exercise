using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
using TradeApi.Application.Features.Trades;
using TradeApi.Domain;
using TradeApi.IntegrationTests.Infrastructure;

namespace TradeApi.IntegrationTests.Features.Trades;

public class CloseTradeTests : ApiTestBase
{
    [Fact]
    public async Task CloseTrade_OpenTrade_ReturnsClosedTrade()
    {
        var open = await FirstTradeWithStatus(TradeStatus.Open);

        var response = await Close(open.Id);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var closed = await response.Content.ReadFromJsonAsync<TradeResponse>(Json);
        Assert.Equal(open with { Status = TradeStatus.Closed }, closed);
    }

    [Fact]
    public async Task CloseTrade_OpenTrade_IsClosedWhenFetchedAgain()
    {
        var open = await FirstTradeWithStatus(TradeStatus.Open);

        await Close(open.Id);

        var fetched = await Client.GetFromJsonAsync<TradeResponse>($"/api/trades/{open.Id}", Json);
        Assert.Equal(TradeStatus.Closed, fetched?.Status);
    }

    [Fact]
    public async Task CloseTrade_ClosedTrade_ReturnsConflictProblem()
    {
        var closed = await FirstTradeWithStatus(TradeStatus.Closed);

        var response = await Close(closed.Id);

        var problem = await AssertProblem(response, HttpStatusCode.Conflict);
        Assert.Equal("Trade.AlreadyClosed", problem.Extensions["code"]?.ToString());
        Assert.Contains(closed.Id.ToString(), problem.Detail);
    }

    [Fact]
    public async Task CloseTrade_UnknownId_ReturnsNotFoundProblem()
    {
        var response = await Close(Guid.NewGuid());

        var problem = await AssertProblem(response, HttpStatusCode.NotFound);
        Assert.Equal("Trade.NotFound", problem.Extensions["code"]?.ToString());
    }

    [Fact]
    public async Task CloseTrade_MalformedId_ReturnsNotFoundProblem()
    {
        var response = await Client.PatchAsync("/api/trades/not-a-guid/close", content: null);

        await AssertProblem(response, HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task CloseTrade_ConcurrentRequests_ExactlyOneSucceeds()
    {
        var open = await FirstTradeWithStatus(TradeStatus.Open);

        var responses = await Task.WhenAll(Enumerable.Range(0, 20).Select(_ => Close(open.Id)));

        Assert.Single(responses, response => response.StatusCode == HttpStatusCode.OK);
        Assert.All(
            responses.Where(response => response.StatusCode != HttpStatusCode.OK),
            response => Assert.Equal(HttpStatusCode.Conflict, response.StatusCode));
    }

    private Task<HttpResponseMessage> Close(Guid id) => Client.PatchAsync($"/api/trades/{id}/close", content: null);

    private async Task<TradeResponse> FirstTradeWithStatus(TradeStatus status)
    {
        var trades = await Client.GetFromJsonAsync<TradeResponse[]>("/api/trades", Json);
        return trades!.First(trade => trade.Status == status);
    }

    private static async Task<ProblemDetails> AssertProblem(HttpResponseMessage response, HttpStatusCode status)
    {
        Assert.Equal(status, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>(Json);
        Assert.NotNull(problem);
        Assert.Equal((int)status, problem.Status);
        return problem;
    }
}
