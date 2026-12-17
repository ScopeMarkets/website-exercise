using System.Net;
using Microsoft.Extensions.DependencyInjection;
using TradeApi.Tests.Infrastructure;

namespace TradeApi.Tests.Endpoints;

public class ErrorHandlingTests : ApiTest
{
    [Fact]
    public async Task Unexpected_exception_returns_500_without_exposing_details()
    {
        // Any failure inside the application will do; a store that cannot be created is easy to set up.
        var client = CreateClientWith(services =>
            services.AddSingleton<TradeStore>(_ => throw new InvalidOperationException("internal detail")));

        var response = await client.GetAsync("/api/trades", CancellationToken);

        var problem = await AssertProblemAsync(response, HttpStatusCode.InternalServerError);
        Assert.DoesNotContain("internal detail", problem.GetRawText());
    }
}
