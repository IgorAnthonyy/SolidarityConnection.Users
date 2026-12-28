using System.Net;
using SolidarityConnection.Users.Api.Tests.Fixtures;

namespace SolidarityConnection.Users.Api.Tests.Observability;

public sealed class ObservabilityEndpointsTests(SolidarityConnectionUsersApiFactory factory)
    : IClassFixture<SolidarityConnectionUsersApiFactory>
{
    [Fact]
    public async Task HealthEndpoint_ShouldReturnOk()
    {
        var client = factory.CreateClient();

        var response = await client.GetAsync("/health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task MetricsEndpoint_ShouldReturnPrometheusMetrics()
    {
        var client = factory.CreateClient();

        var response = await client.GetAsync("/metrics");
        var body = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("http_requests", body);
    }
}
