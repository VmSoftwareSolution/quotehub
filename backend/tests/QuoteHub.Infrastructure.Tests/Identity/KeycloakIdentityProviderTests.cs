using System.Net;
using System.Text.Json.Nodes;
using QuoteHub.Infrastructure.Identity;

namespace QuoteHub.Infrastructure.Tests.Identity;

public sealed class KeycloakIdentityProviderTests
{
    private const string _first = "first";
    private const string _second = "second";

    private readonly FakeKeycloak _keycloak = new();
    private readonly KeycloakIdentityProvider _provider;

    public KeycloakIdentityProviderTests()
    {
        _provider = new KeycloakIdentityProvider(new HttpClient(_keycloak) { BaseAddress = new Uri("https://keycloak.test/admin/realms/quotehub/") });
    }

    [Fact]
    public async Task SetUsersEnabledAsync_Disable_KeepsTheRestOfTheRepresentationAndClosesSessions()
    {
        await _provider.SetUsersEnabledAsync([_first], false, CancellationToken.None);

        var sent = _keycloak.Puts[_first].Single();
        Assert.False(sent["enabled"]!.GetValue<bool>());
        Assert.Equal("first@acme.co", sent["email"]!.GetValue<string>());
        Assert.Equal("Carlos", sent["firstName"]!.GetValue<string>());
        Assert.Equal("tenant-1", sent["attributes"]!["tenant_id"]![0]!.GetValue<string>());
        Assert.Contains($"POST users/{_first}/logout", _keycloak.Calls);
    }

    [Fact]
    public async Task SetUsersEnabledAsync_Enable_DoesNotCloseSessions()
    {
        await _provider.SetUsersEnabledAsync([_first], true, CancellationToken.None);

        Assert.True(_keycloak.Puts[_first].Single()["enabled"]!.GetValue<bool>());
        Assert.DoesNotContain(_keycloak.Calls, call => call.EndsWith("/logout", StringComparison.Ordinal));
    }

    [Fact]
    public async Task SetUsersEnabledAsync_UserMissingInKeycloak_SkipsIt()
    {
        _keycloak.Missing.Add(_first);

        await _provider.SetUsersEnabledAsync([_first, _second], false, CancellationToken.None);

        Assert.False(_keycloak.Puts.ContainsKey(_first));
        Assert.Single(_keycloak.Puts[_second]);
    }

    [Fact]
    public async Task SetUsersEnabledAsync_SecondUserFails_RevertsTheFirstAndRethrows()
    {
        _keycloak.FailingPuts.Add(_second);

        await Assert.ThrowsAsync<HttpRequestException>(() => _provider.SetUsersEnabledAsync([_first, _second], false, CancellationToken.None));

        Assert.Equal([false, true], _keycloak.Puts[_first].Select(p => p["enabled"]!.GetValue<bool>()));
    }

    private sealed class FakeKeycloak : HttpMessageHandler
    {
        public List<string> Calls { get; } = [];

        public Dictionary<string, List<JsonObject>> Puts { get; } = [];

        public HashSet<string> Missing { get; } = [];

        public HashSet<string> FailingPuts { get; } = [];

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var path = request.RequestUri!.AbsolutePath.Replace("/admin/realms/quotehub/", "", StringComparison.Ordinal);
            Calls.Add($"{request.Method} {path}");
            var userId = path.Split('/')[1];

            if (Missing.Contains(userId))
            {
                return new HttpResponseMessage(HttpStatusCode.NotFound);
            }

            if (request.Method == HttpMethod.Get)
            {
                return new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(
                        $$$"""{"id":"{{{userId}}}","email":"{{{userId}}}@acme.co","firstName":"Carlos","enabled":true,"attributes":{"tenant_id":["tenant-1"]}}""",
                        System.Text.Encoding.UTF8,
                        "application/json"),
                };
            }

            if (request.Method == HttpMethod.Put)
            {
                if (FailingPuts.Contains(userId))
                {
                    return new HttpResponseMessage(HttpStatusCode.InternalServerError);
                }

                var body = JsonNode.Parse(await request.Content!.ReadAsStringAsync(cancellationToken))!.AsObject();
                Puts.TryAdd(userId, []);
                Puts[userId].Add(body);
            }

            return new HttpResponseMessage(HttpStatusCode.NoContent);
        }
    }
}
