using System.Net;
using System.Text.Json.Nodes;
using QuoteHub.Application.Interfaces;
using QuoteHub.Domain.Enums;
using QuoteHub.Domain.Exceptions;
using QuoteHub.Domain.Messages;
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

    private static NewIdentityUser Carlos() => new()
    {
        Email = "carlos@acme.co",
        FullName = "Carlos Gómez",
        TemporaryPassword = "Temporal123*",
        Role = UserRole.Admin,
    };

    [Fact]
    public async Task ProvisionUserAsync_NewEmail_CreatesAccountWithTemporaryPasswordAndRole()
    {
        var identity = await _provider.ProvisionUserAsync(Carlos(), CancellationToken.None);

        Assert.Equal(new ProvisionedIdentity("created-id", IsNew: true, WasDisabled: false), identity);
        var created = _keycloak.Posts["users"].Single();
        Assert.Equal("carlos@acme.co", created["email"]!.GetValue<string>());
        Assert.True(created["credentials"]![0]!["temporary"]!.GetValue<bool>());
        Assert.Equal("UPDATE_PASSWORD", created["requiredActions"]![0]!.GetValue<string>());
        Assert.Null(created["attributes"]);
        Assert.Contains("POST users/created-id/role-mappings/realm", _keycloak.Calls);
    }

    [Fact]
    public async Task ProvisionUserAsync_ExistingEmail_ReusesTheAccountWithoutTouchingItsPassword()
    {
        _keycloak.ExistingByEmail["carlos@acme.co"] = (_first, Enabled: true);

        var identity = await _provider.ProvisionUserAsync(Carlos(), CancellationToken.None);

        Assert.Equal(new ProvisionedIdentity(_first, IsNew: false, WasDisabled: false), identity);
        Assert.False(_keycloak.Posts.ContainsKey("users"));
        Assert.False(_keycloak.Puts.ContainsKey(_first));
        Assert.Contains($"POST users/{_first}/role-mappings/realm", _keycloak.Calls);
    }

    [Fact]
    public async Task ProvisionUserAsync_ExistingDisabledAccount_EnablesItAgain()
    {
        _keycloak.ExistingByEmail["carlos@acme.co"] = (_first, Enabled: false);

        var identity = await _provider.ProvisionUserAsync(Carlos(), CancellationToken.None);

        Assert.Equal(new ProvisionedIdentity(_first, IsNew: false, WasDisabled: true), identity);
        Assert.True(_keycloak.Puts[_first].Single()["enabled"]!.GetValue<bool>());
    }

    [Fact]
    public async Task ProvisionUserAsync_UsernameTakenByAnotherAccount_ThrowsConflict()
    {
        _keycloak.ConflictOnCreate = true;

        var exception = await Assert.ThrowsAsync<ConflictException>(() => _provider.ProvisionUserAsync(Carlos(), CancellationToken.None));

        Assert.Equal(ErrorCode.UserEmailAlreadyRegistered, exception.Code);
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

        public Dictionary<string, List<JsonObject>> Posts { get; } = [];

        public Dictionary<string, (string Id, bool Enabled)> ExistingByEmail { get; } = [];

        public bool ConflictOnCreate { get; set; }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var path = request.RequestUri!.AbsolutePath.Replace("/admin/realms/quotehub/", "", StringComparison.Ordinal);
            Calls.Add($"{request.Method} {path}");

            if (path == "users" && request.Method == HttpMethod.Get)
            {
                return SearchByEmail(request.RequestUri!);
            }

            if (path == "users" && request.Method == HttpMethod.Post)
            {
                return await CreateUser(request, cancellationToken);
            }

            if (path.StartsWith("roles/", StringComparison.Ordinal))
            {
                return Json($$"""{"id":"role-id","name":"{{path.Split('/')[1]}}"}""");
            }

            var userId = path.Split('/')[1];

            if (Missing.Contains(userId))
            {
                return new HttpResponseMessage(HttpStatusCode.NotFound);
            }

            if (request.Method == HttpMethod.Get)
            {
                var enabled = !ExistingByEmail.Values.Any(u => u.Id == userId && !u.Enabled);
                return Json(
                    $$$"""{"id":"{{{userId}}}","email":"{{{userId}}}@acme.co","firstName":"Carlos","enabled":{{{(enabled ? "true" : "false")}}},"attributes":{"tenant_id":["tenant-1"]}}""");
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

        private HttpResponseMessage SearchByEmail(Uri uri)
        {
            var email = Uri.UnescapeDataString(uri.Query.Split('&')[0].Replace("?email=", "", StringComparison.Ordinal));
            return ExistingByEmail.TryGetValue(email, out var user)
                ? Json($$$"""[{"id":"{{{user.Id}}}","email":"{{{email}}}","enabled":{{{(user.Enabled ? "true" : "false")}}}}]""")
                : Json("[]");
        }

        private async Task<HttpResponseMessage> CreateUser(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            if (ConflictOnCreate)
            {
                return new HttpResponseMessage(HttpStatusCode.Conflict);
            }

            var body = JsonNode.Parse(await request.Content!.ReadAsStringAsync(cancellationToken))!.AsObject();
            Posts.TryAdd("users", []);
            Posts["users"].Add(body);

            var response = new HttpResponseMessage(HttpStatusCode.Created);
            response.Headers.Location = new Uri("https://keycloak.test/admin/realms/quotehub/users/created-id");
            return response;
        }

        private static HttpResponseMessage Json(string content) => new(HttpStatusCode.OK)
        {
            Content = new StringContent(content, System.Text.Encoding.UTF8, "application/json"),
        };
    }
}
