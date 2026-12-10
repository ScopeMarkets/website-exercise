using System.Net;

namespace TradeApi.IntegrationTests.Infrastructure;

public class ErrorHandlingTests : ApiTestBase
{
    [Fact]
    public async Task UnknownRoute_ReturnsProblemDetails()
    {
        var response = await Client.GetAsync("/api/does-not-exist");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
    }
}
