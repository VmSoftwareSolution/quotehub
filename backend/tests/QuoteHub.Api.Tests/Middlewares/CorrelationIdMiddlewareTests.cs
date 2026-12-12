using QuoteHub.Api.Middlewares;

namespace QuoteHub.Api.Tests.Middlewares;

public class CorrelationIdMiddlewareTests(QuoteHubApiFactory factory) : IClassFixture<QuoteHubApiFactory>
{
    private readonly QuoteHubApiFactory _factory = factory;

    [Fact]
    public async Task Request_WithSafeId_EchoesIt()
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, "/health/live");
        request.Headers.Add(CorrelationIdMiddleware.HeaderName, "abc-123");

        var response = await _factory.CreateClient().SendAsync(request);

        Assert.Equal("abc-123", response.Headers.GetValues(CorrelationIdMiddleware.HeaderName).Single());
    }

    [Fact]
    public async Task Request_WithoutId_GetsAGeneratedOne()
    {
        var response = await _factory.CreateClient().GetAsync("/health/live");

        Assert.True(Guid.TryParse(response.Headers.GetValues(CorrelationIdMiddleware.HeaderName).Single(), out _));
    }

    [Fact]
    public async Task Request_WithUnsafeId_GetsItReplaced()
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, "/health/live");
        request.Headers.TryAddWithoutValidation(CorrelationIdMiddleware.HeaderName, "x\" forged=log");

        var response = await _factory.CreateClient().SendAsync(request);

        Assert.True(Guid.TryParse(response.Headers.GetValues(CorrelationIdMiddleware.HeaderName).Single(), out _));
    }
}
