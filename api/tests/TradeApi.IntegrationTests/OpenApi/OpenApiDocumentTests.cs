using System.Text.Json;

namespace TradeApi.IntegrationTests.OpenApi;

/// <summary>Checks the OpenAPI document written at build time, which the web client is generated from.</summary>
public class OpenApiDocumentTests
{
    private static readonly JsonElement Paths = LoadPaths();

    [Theory]
    [InlineData("/api/trades", "get", "ListTrades", new[] { "200" })]
    [InlineData("/api/trades", "post", "CreateTrade", new[] { "201", "400" })]
    [InlineData("/api/trades/{id}", "get", "GetTrade", new[] { "200", "404" })]
    [InlineData("/api/trades/{id}/close", "patch", "CloseTrade", new[] { "200", "404", "409" })]
    public void Document_DescribesOperationWithAllStatuses(string path, string method, string operationId, string[] statuses)
    {
        var operation = Paths.GetProperty(path).GetProperty(method);

        Assert.Equal(operationId, operation.GetProperty("operationId").GetString());
        Assert.Equal(statuses, operation.GetProperty("responses").EnumerateObject().Select(response => response.Name).Order());
    }

    [Theory]
    [InlineData("/api/health", "get", "Health")]
    [InlineData("/api/trades", "get", "Trades")]
    [InlineData("/api/trades/{id}/close", "patch", "Trades")]
    public void Document_GroupsOperationsByArea(string path, string method, string tag)
    {
        var tags = Paths.GetProperty(path).GetProperty(method).GetProperty("tags");

        Assert.Equal([tag], tags.EnumerateArray().Select(element => element.GetString()));
    }

    [Theory]
    [InlineData("/api/trades", "post", "400")]
    [InlineData("/api/trades/{id}", "get", "404")]
    [InlineData("/api/trades/{id}/close", "patch", "404")]
    [InlineData("/api/trades/{id}/close", "patch", "409")]
    public void Document_DescribesErrorsAsProblemJson(string path, string method, string status)
    {
        var content = Paths.GetProperty(path).GetProperty(method)
            .GetProperty("responses").GetProperty(status).GetProperty("content");

        Assert.True(content.TryGetProperty("application/problem+json", out _));
    }

    private static JsonElement LoadPaths()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null && !File.Exists(Path.Combine(directory.FullName, "TradeManagement.sln")))
        {
            directory = directory.Parent;
        }

        var file = Path.Combine(
            directory?.FullName ?? throw new DirectoryNotFoundException("TradeManagement.sln not found."),
            "openapi",
            "TradeApi.json");
        using var document = JsonDocument.Parse(File.ReadAllText(file));
        return document.RootElement.GetProperty("paths").Clone();
    }
}
