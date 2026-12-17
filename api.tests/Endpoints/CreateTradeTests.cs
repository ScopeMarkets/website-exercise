using System.Net;
using System.Net.Http.Json;
using System.Text;
using TradeApi.Tests.Infrastructure;

namespace TradeApi.Tests.Endpoints;

public class CreateTradeTests : ApiTest
{
    [Fact]
    public async Task Creates_an_open_trade_from_the_request()
    {
        var before = DateTimeOffset.UtcNow;

        var response = await PostAsync(Client, ValidRequest());

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var created = await ReadAsync<Trade>(response);
        Assert.NotEqual(Guid.Empty, created.Id);
        Assert.Equal("GBPUSD", created.Symbol);
        Assert.Equal(TradeSide.Sell, created.Side);
        Assert.Equal(1500.5m, created.Quantity);
        Assert.Equal(1.2734m, created.Price);
        Assert.Equal(TradeStatus.Open, created.Status);
        Assert.InRange(created.CreatedAt, before, DateTimeOffset.UtcNow);
    }

    [Fact]
    public async Task Location_header_points_to_the_created_trade()
    {
        var response = await PostAsync(Client, ValidRequest());

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var created = await ReadAsync<Trade>(response);
        var stored = await Client.GetAsync(response.Headers.Location, CancellationToken);
        Assert.Equal(HttpStatusCode.OK, stored.StatusCode);
        Assert.Equal(created, await ReadAsync<Trade>(stored));
    }

    [Fact]
    public async Task Created_trade_is_added_to_the_list()
    {
        var existing = NewTrade();
        var client = CreateClientWith(existing);

        var response = await PostAsync(client, ValidRequest());

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var created = await ReadAsync<Trade>(response);
        Assert.Equal([created, existing], await GetTradesAsync(client));
    }

    [Theory]
    [InlineData(" eurusd ", "EURUSD")]
    [InlineData("ABCDEFGHIJKLMNOPQRST", "ABCDEFGHIJKLMNOPQRST")] // 20 characters, the longest allowed
    public async Task Symbol_is_trimmed_and_upper_cased(string symbol, string expected)
    {
        var request = ValidRequest();
        request["symbol"] = symbol;

        var response = await PostAsync(Client, request);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal(expected, (await ReadAsync<Trade>(response)).Symbol);
    }

    [Fact]
    public async Task Id_status_and_creation_time_from_the_client_are_ignored()
    {
        var before = DateTimeOffset.UtcNow;
        var clientId = Guid.NewGuid();
        var request = ValidRequest();
        request["id"] = clientId;
        request["status"] = "Closed";
        request["createdAt"] = "2000-01-01T00:00:00Z";

        var response = await PostAsync(Client, request);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var created = await ReadAsync<Trade>(response);
        Assert.NotEqual(clientId, created.Id);
        Assert.Equal(TradeStatus.Open, created.Status);
        Assert.True(created.CreatedAt >= before);
    }

    [Theory]
    [InlineData("symbol", null)]
    [InlineData("symbol", "")]
    [InlineData("symbol", "   ")]
    [InlineData("symbol", "ABCDEFGHIJKLMNOPQRSTU")] // 21 characters
    [InlineData("side", null)]
    [InlineData("side", "")]
    [InlineData("side", "Hold")]
    [InlineData("side", "buy")]
    [InlineData("side", "0")] // Enum.TryParse would accept this one and the next two
    [InlineData("side", "7")]
    [InlineData("side", "Buy,Sell")]
    [InlineData("quantity", null)]
    [InlineData("quantity", 0)]
    [InlineData("quantity", -1)]
    [InlineData("price", null)]
    [InlineData("price", 0)]
    [InlineData("price", -0.01)]
    public async Task Invalid_value_is_rejected_with_an_error_for_that_field(string field, object? value)
    {
        var existing = NewTrade();
        var client = CreateClientWith(existing);
        var request = ValidRequest();
        request[field] = value;

        var response = await PostAsync(client, request);

        Assert.Equal([field], await ReadInvalidFieldsAsync(response));
        Assert.Equal([existing], await GetTradesAsync(client));
    }

    [Fact]
    public async Task All_invalid_fields_are_reported_at_once()
    {
        var response = await PostAsync(Client, new Dictionary<string, object?>());

        Assert.Equal(["price", "quantity", "side", "symbol"], await ReadInvalidFieldsAsync(response));
    }

    // The framework rejects these before the endpoint runs. In Development it answers with
    // a stack trace by default, so this checks the error handling of the whole application.
    [Theory]
    [InlineData("")]
    [InlineData("null")]
    [InlineData("{\"symbol\":")]
    [InlineData("{\"symbol\":\"EURUSD\",\"side\":7,\"quantity\":1,\"price\":1}")]
    [InlineData("{\"symbol\":\"EURUSD\",\"side\":\"Buy\",\"quantity\":\"abc\",\"price\":1}")]
    [InlineData("{\"symbol\":\"EURUSD\",\"side\":\"Buy\",\"quantity\":1e30,\"price\":1}")] // does not fit into a decimal
    public async Task Unreadable_body_is_rejected_without_exposing_internals(string body)
    {
        var content = new StringContent(body, Encoding.UTF8, "application/json");

        var response = await Client.PostAsync("/api/trades", content, CancellationToken);

        await AssertProblemAsync(response, HttpStatusCode.BadRequest);
    }

    private static Dictionary<string, object?> ValidRequest() => new()
    {
        ["symbol"] = "GBPUSD",
        ["side"] = "Sell",
        ["quantity"] = 1500.5m,
        ["price"] = 1.2734m
    };

    private static Task<HttpResponseMessage> PostAsync(HttpClient client, Dictionary<string, object?> request) =>
        client.PostAsJsonAsync("/api/trades", request, CancellationToken);

    /// <summary>Returns the names of the fields that have at least one error message, in alphabetical order.</summary>
    private static async Task<string[]> ReadInvalidFieldsAsync(HttpResponseMessage response)
    {
        var problem = await AssertProblemAsync(response, HttpStatusCode.BadRequest);
        return problem.GetProperty("errors").EnumerateObject()
            .Where(field => field.Value.EnumerateArray().Any(message => !string.IsNullOrWhiteSpace(message.GetString())))
            .Select(field => field.Name)
            .Order(StringComparer.Ordinal)
            .ToArray();
    }
}
