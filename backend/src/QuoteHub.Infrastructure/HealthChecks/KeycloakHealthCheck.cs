using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Options;
using QuoteHub.Infrastructure.Identity;

namespace QuoteHub.Infrastructure.HealthChecks;

internal sealed class KeycloakHealthCheck(IHttpClientFactory httpClientFactory, IOptions<KeycloakOptions> options) : IHealthCheck
{
    public const string HttpClientName = "keycloak-health";

    private readonly IHttpClientFactory _httpClientFactory = httpClientFactory;
    private readonly KeycloakOptions _options = options.Value;

    public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        var httpClient = _httpClientFactory.CreateClient(HttpClientName);
        using var response = await httpClient.GetAsync($"{_options.Authority}/.well-known/openid-configuration", cancellationToken);

        return response.IsSuccessStatusCode
            ? HealthCheckResult.Healthy()
            : HealthCheckResult.Unhealthy($"Keycloak answered {(int)response.StatusCode}.");
    }
}
