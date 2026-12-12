using System.Net.Http.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Options;

namespace QuoteHub.Infrastructure.Identity;

internal sealed class KeycloakAdminTokenProvider(
    IHttpClientFactory httpClientFactory,
    IOptions<KeycloakOptions> options,
    TimeProvider timeProvider)
{
    public const string HttpClientName = "keycloak-token";

    private static readonly TimeSpan _refreshMargin = TimeSpan.FromSeconds(30);

    private readonly IHttpClientFactory _httpClientFactory = httpClientFactory;
    private readonly KeycloakOptions _options = options.Value;
    private readonly TimeProvider _timeProvider = timeProvider;
    private readonly SemaphoreSlim _refreshLock = new(1, 1);

    private string? _accessToken;
    private DateTimeOffset _expiresAt;

    public async Task<string> GetAccessTokenAsync(CancellationToken cancellationToken)
    {
        if (IsCurrent())
        {
            return _accessToken!;
        }

        await _refreshLock.WaitAsync(cancellationToken);
        try
        {
            if (!IsCurrent())
            {
                await RefreshAsync(cancellationToken);
            }

            return _accessToken!;
        }
        finally
        {
            _refreshLock.Release();
        }
    }

    private bool IsCurrent() => _accessToken is not null && _timeProvider.GetUtcNow() < _expiresAt - _refreshMargin;

    private async Task RefreshAsync(CancellationToken cancellationToken)
    {
        var httpClient = _httpClientFactory.CreateClient(HttpClientName);
        using var request = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["grant_type"] = "client_credentials",
            ["client_id"] = _options.AdminClientId,
            ["client_secret"] = _options.AdminClientSecret,
        });

        using var response = await httpClient.PostAsync($"{_options.Authority}/protocol/openid-connect/token", request, cancellationToken);
        response.EnsureSuccessStatusCode();

        var token = await response.Content.ReadFromJsonAsync<TokenResponse>(cancellationToken)
            ?? throw new InvalidOperationException("Keycloak returned an empty token response.");

        _accessToken = token.AccessToken;
        _expiresAt = _timeProvider.GetUtcNow().AddSeconds(token.ExpiresIn);
    }

    private sealed record TokenResponse(
        [property: JsonPropertyName("access_token")] string AccessToken,
        [property: JsonPropertyName("expires_in")] int ExpiresIn);
}
