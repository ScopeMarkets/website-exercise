using System.Net;
using TradeApi.Tests.Infrastructure;

namespace TradeApi.Tests.Endpoints;

/// <summary>
/// A website can point its own domain name at 127.0.0.1 (DNS rebinding). The browser then treats the API as
/// part of that site and lets it read and change trades, so requests for unknown host names must be refused.
/// </summary>
public class AllowedHostsTests : ApiTest
{
    [Theory]
    [InlineData("localhost:5050")]
    [InlineData("localhost:5173")] // the Vite proxy passes on the host of the page
    [InlineData("127.0.0.1:5050")]
    [InlineData("[::1]:5050")]
    public async Task Requests_for_this_computer_are_accepted(string host)
    {
        Assert.Equal(HttpStatusCode.OK, await GetTradesStatusAsync(host));
    }

    [Theory]
    [InlineData("attacker.example:5050")]
    [InlineData("localhost.attacker.example:5050")]
    public async Task Requests_for_other_hosts_are_refused(string host)
    {
        Assert.Equal(HttpStatusCode.BadRequest, await GetTradesStatusAsync(host));
    }

    private async Task<HttpStatusCode> GetTradesStatusAsync(string host)
    {
        var request = new HttpRequestMessage(HttpMethod.Get, "/api/trades") { Headers = { Host = host } };
        var response = await Client.SendAsync(request, CancellationToken);
        return response.StatusCode;
    }
}
