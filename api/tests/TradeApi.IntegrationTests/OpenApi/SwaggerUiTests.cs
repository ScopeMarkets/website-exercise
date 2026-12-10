using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using TradeApi.IntegrationTests.Infrastructure;

namespace TradeApi.IntegrationTests.OpenApi;

/// <summary>Checks the API description served in Development: Swagger UI at the root and its OpenAPI document.</summary>
public class SwaggerUiTests : ApiTestBase
{
    [Fact]
    public async Task Root_ServesSwaggerUi()
    {
        var response = await Client.GetAsync("/");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("text/html", response.Content.Headers.ContentType?.MediaType);
        Assert.Contains("swagger-ui", await response.Content.ReadAsStringAsync(), StringComparison.Ordinal);
    }

    [Fact]
    public async Task Document_IsServedForSwaggerUi()
    {
        var response = await Client.GetAsync("/swagger/v1/swagger.json");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.True(document.RootElement.GetProperty("paths").TryGetProperty("/api/trades", out _));
    }

    [Theory]
    [InlineData("/")]
    [InlineData("/swagger/v1/swagger.json")]
    public async Task OutsideDevelopment_NothingIsServed(string path)
    {
        await using var factory = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder => builder.UseEnvironment("Production"));
        using var client = factory.CreateClient();

        var response = await client.GetAsync(path);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
