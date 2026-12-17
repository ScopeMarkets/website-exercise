using System.Net;
using System.Text.Json;
using TradeApi.Tests.Infrastructure;

namespace TradeApi.Tests.Endpoints;

public class HealthTests : ApiTest
{
    [Fact]
    public async Task Returns_ok_status()
    {
        var response = await Client.GetAsync("/api/health", CancellationToken);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await ReadAsync<JsonElement>(response);
        Assert.Equal("ok", body.GetProperty("status").GetString());
    }
}
