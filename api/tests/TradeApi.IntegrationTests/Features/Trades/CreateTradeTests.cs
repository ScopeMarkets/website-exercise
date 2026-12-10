using System.Net;
using System.Net.Http.Json;
using System.Text;
using Microsoft.AspNetCore.Http;
using TradeApi.Application.Features.Trades;
using TradeApi.Domain;
using TradeApi.IntegrationTests.Infrastructure;

namespace TradeApi.IntegrationTests.Features.Trades;

public class CreateTradeTests : ApiTestBase
{
    [Fact]
    public async Task CreateTrade_ValidRequest_ReturnsCreatedWithLocationAndTrade()
    {
        var response = await PostJson("""{ "symbol": "EURUSD", "side": "Buy", "quantity": 1500, "price": 1.0825 }""");

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var trade = await response.Content.ReadFromJsonAsync<TradeResponse>(Json);
        Assert.NotNull(trade);
        Assert.NotEqual(Guid.Empty, trade.Id);
        Assert.Equal("EURUSD", trade.Symbol);
        Assert.Equal(TradeSide.Buy, trade.Side);
        Assert.Equal(1500m, trade.Quantity);
        Assert.Equal(1.0825m, trade.Price);
        Assert.Equal(TradeStatus.Open, trade.Status);
        Assert.Equal($"/api/trades/{trade.Id}", response.Headers.Location?.AbsolutePath);
    }

    [Fact]
    public async Task CreateTrade_ValidRequest_IsReturnedByGetAndListedFirst()
    {
        var created = await (await PostJson("""{ "symbol": "GBPUSD", "side": "Sell", "quantity": 10, "price": 1.27 }"""))
            .Content.ReadFromJsonAsync<TradeResponse>(Json);

        var fetched = await Client.GetFromJsonAsync<TradeResponse>($"/api/trades/{created!.Id}", Json);
        var listed = await Client.GetFromJsonAsync<TradeResponse[]>("/api/trades", Json);

        Assert.Equal(created, fetched);
        Assert.Equal(11, listed!.Length);
        Assert.Equal(created, listed[0]);
    }

    [Theory]
    [InlineData("\"Sell\"")]
    [InlineData("\"sell\"")]
    [InlineData("1")]
    [InlineData("\"1\"")]
    public async Task CreateTrade_SideAsNameOrNumber_IsAccepted(string side)
    {
        var response = await PostJson($$"""{ "symbol": "EURUSD", "side": {{side}}, "quantity": 1, "price": 1 }""");

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal(TradeSide.Sell, (await response.Content.ReadFromJsonAsync<TradeResponse>(Json))?.Side);
    }

    [Fact]
    public async Task CreateTrade_EmptyObject_ReturnsErrorForEveryField()
    {
        var problem = await AssertValidationProblem(await PostJson("{}"));

        Assert.Equal(["price", "quantity", "side", "symbol"], problem.Errors.Keys.Order());
    }

    [Theory]
    [InlineData("""{ "symbol": "   ", "side": "Buy", "quantity": 1, "price": 1 }""", "symbol")]
    [InlineData("""{ "symbol": "EURUSD", "side": 5, "quantity": 1, "price": 1 }""", "side")]
    [InlineData("""{ "symbol": "EURUSD", "side": "5", "quantity": 1, "price": 1 }""", "side")]
    [InlineData("""{ "symbol": "EURUSD", "side": "Buy", "quantity": 0, "price": 1 }""", "quantity")]
    [InlineData("""{ "symbol": "EURUSD", "side": "Buy", "quantity": -5, "price": 1 }""", "quantity")]
    [InlineData("""{ "symbol": "EURUSD", "side": "Buy", "quantity": 1, "price": 0 }""", "price")]
    [InlineData("""{ "symbol": "EURUSD", "side": "Buy", "quantity": 1, "price": -1.5 }""", "price")]
    public async Task CreateTrade_InvalidField_ReturnsErrorForThatFieldOnly(string body, string field)
    {
        var problem = await AssertValidationProblem(await PostJson(body));

        Assert.Equal([field], problem.Errors.Keys);
    }

    [Theory]
    [InlineData("""{ "symbol": "EURUSD", """)]
    [InlineData("""{ "symbol": "EURUSD", "side": "Buy", "quantity": "lots", "price": 1 }""")]
    [InlineData("""{ "symbol": "EURUSD", "side": "Hold", "quantity": 1, "price": 1 }""")]
    [InlineData("")]
    public async Task CreateTrade_MalformedBody_ReturnsBadRequestProblem(string body)
    {
        var response = await PostJson(body);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task CreateTrade_InvalidRequest_DoesNotStoreTrade()
    {
        await PostJson("""{ "symbol": "EURUSD", "side": "Buy", "quantity": 0, "price": 1 }""");

        var listed = await Client.GetFromJsonAsync<TradeResponse[]>("/api/trades", Json);
        Assert.Equal(10, listed!.Length);
    }

    private Task<HttpResponseMessage> PostJson(string body) =>
        Client.PostAsync("/api/trades", new StringContent(body, Encoding.UTF8, "application/json"));

    private static async Task<HttpValidationProblemDetails> AssertValidationProblem(HttpResponseMessage response)
    {
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        var problem = await response.Content.ReadFromJsonAsync<HttpValidationProblemDetails>(Json);
        Assert.NotNull(problem);
        Assert.Equal(400, problem.Status);
        Assert.Equal("Trade.Invalid", problem.Extensions["code"]?.ToString());
        Assert.All(problem.Errors.Values, Assert.NotEmpty);
        return problem;
    }
}
