using System.Net;
using System.Net.Http.Json;
using TradeApi.Features.Health;
using TradeApi.IntegrationTests.Infrastructure;

namespace TradeApi.IntegrationTests.Features.Health;

public class HealthTests : ApiTestBase
{
    [Fact]
    public async Task Health_ReturnsOkStatus()
    {
        var response = await Client.GetAsync("/api/health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<HealthResponse>(Json);
        Assert.Equal("ok", body?.Status);
    }
}
