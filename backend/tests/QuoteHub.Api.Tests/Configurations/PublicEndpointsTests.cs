using System.Net;

namespace QuoteHub.Api.Tests.Configurations;

public class PublicEndpointsTests(QuoteHubApiFactory factory) : IClassFixture<QuoteHubApiFactory>
{
    private readonly QuoteHubApiFactory _factory = factory;

    [Fact]
    public async Task HealthLive_IsAnonymousAndHealthy()
    {
        var response = await _factory.CreateClient().GetAsync("/health/live");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("\"status\":\"Healthy\"", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Swagger_IsOffUnlessEnabled()
    {
        var response = await _factory.CreateClient().GetAsync("/openapi/v1.json");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
