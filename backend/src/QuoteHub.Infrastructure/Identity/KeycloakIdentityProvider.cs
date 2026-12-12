using System.Net;
using System.Net.Http.Json;
using System.Text.Json.Nodes;
using QuoteHub.Application.Interfaces;
using QuoteHub.Domain.Enums;
using QuoteHub.Domain.Exceptions;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Infrastructure.Identity;

internal sealed class KeycloakIdentityProvider(HttpClient httpClient) : IIdentityProvider
{
    private const string _updatePasswordAction = "UPDATE_PASSWORD";

    private readonly HttpClient _httpClient = httpClient;

    public async Task<ProvisionedIdentity> ProvisionUserAsync(NewIdentityUser user, CancellationToken cancellationToken)
    {
        var existing = await FindByEmailAsync(user.Email, cancellationToken);

        return existing is null
            ? new ProvisionedIdentity(await CreateUserAsync(user, cancellationToken), IsNew: true, WasDisabled: false)
            : await LinkExistingUserAsync(existing, user.Role, cancellationToken);
    }

    public async Task DeleteUserAsync(string identityId, CancellationToken cancellationToken)
    {
        using var response = await _httpClient.DeleteAsync($"users/{identityId}", cancellationToken);
        if (response.StatusCode != HttpStatusCode.NotFound)
        {
            response.EnsureSuccessStatusCode();
        }
    }

    public async Task SetUsersEnabledAsync(IReadOnlyList<string> identityIds, bool enabled, CancellationToken cancellationToken)
    {
        var switched = new List<string>();

        try
        {
            foreach (var identityId in identityIds)
            {
                await SetUserEnabledAsync(identityId, enabled, cancellationToken);
                switched.Add(identityId);
            }
        }
        catch
        {
            foreach (var identityId in switched)
            {
                await SetUserEnabledAsync(identityId, !enabled, CancellationToken.None);
            }

            throw;
        }
    }

    private async Task<JsonObject?> FindByEmailAsync(string email, CancellationToken cancellationToken)
    {
        var users = await _httpClient.GetFromJsonAsync<JsonArray>(
            $"users?email={Uri.EscapeDataString(email)}&exact=true&briefRepresentation=false", cancellationToken) ?? [];

        return users
            .OfType<JsonObject>()
            .FirstOrDefault(u => string.Equals(u["email"]?.GetValue<string>(), email, StringComparison.OrdinalIgnoreCase));
    }

    private async Task<string> CreateUserAsync(NewIdentityUser user, CancellationToken cancellationToken)
    {
        var representation = new
        {
            username = user.Email,
            email = user.Email,
            firstName = user.FullName,
            enabled = true,
            credentials = new[] { new { type = "password", value = user.TemporaryPassword, temporary = true } },
            requiredActions = new[] { _updatePasswordAction },
        };

        using var response = await _httpClient.PostAsJsonAsync("users", representation, cancellationToken);
        if (response.StatusCode == HttpStatusCode.Conflict)
        {
            throw new ConflictException(ErrorCode.UserEmailAlreadyRegistered, Message.UserEmailAlreadyRegistered);
        }

        response.EnsureSuccessStatusCode();

        var identityId = response.Headers.Location?.Segments[^1]
            ?? throw new InvalidOperationException("Keycloak created the user without returning its location.");

        try
        {
            await AssignRealmRoleAsync(identityId, ToRealmRole(user.Role), cancellationToken);
        }
        catch
        {
            await DeleteUserAsync(identityId, CancellationToken.None);
            throw;
        }

        return identityId;
    }

    private async Task<ProvisionedIdentity> LinkExistingUserAsync(JsonObject existing, UserRole role, CancellationToken cancellationToken)
    {
        var identityId = existing["id"]?.GetValue<string>()
            ?? throw new InvalidOperationException("Keycloak returned a user without id.");
        var wasDisabled = existing["enabled"]?.GetValue<bool>() == false;

        if (wasDisabled)
        {
            await SetUserEnabledAsync(identityId, true, cancellationToken);
        }

        try
        {
            await AssignRealmRoleAsync(identityId, ToRealmRole(role), cancellationToken);
        }
        catch when (wasDisabled)
        {
            await SetUserEnabledAsync(identityId, false, CancellationToken.None);
            throw;
        }

        return new ProvisionedIdentity(identityId, IsNew: false, wasDisabled);
    }

    private async Task SetUserEnabledAsync(string identityId, bool enabled, CancellationToken cancellationToken)
    {
        using var current = await _httpClient.GetAsync($"users/{identityId}", cancellationToken);
        if (current.StatusCode == HttpStatusCode.NotFound)
        {
            return;
        }

        current.EnsureSuccessStatusCode();

        var representation = await current.Content.ReadFromJsonAsync<JsonObject>(cancellationToken)
            ?? throw new InvalidOperationException($"Keycloak returned an empty representation for user '{identityId}'.");
        representation["enabled"] = enabled;

        using var updated = await _httpClient.PutAsJsonAsync($"users/{identityId}", representation, cancellationToken);
        updated.EnsureSuccessStatusCode();

        if (!enabled)
        {
            using var loggedOut = await _httpClient.PostAsync($"users/{identityId}/logout", null, cancellationToken);
            loggedOut.EnsureSuccessStatusCode();
        }
    }

    private async Task AssignRealmRoleAsync(string identityId, string roleName, CancellationToken cancellationToken)
    {
        var role = await _httpClient.GetFromJsonAsync<RoleRepresentation>($"roles/{roleName}", cancellationToken)
            ?? throw new InvalidOperationException($"Realm role '{roleName}' does not exist in Keycloak.");

        using var response = await _httpClient.PostAsJsonAsync($"users/{identityId}/role-mappings/realm", new[] { role }, cancellationToken);
        response.EnsureSuccessStatusCode();
    }

    private static string ToRealmRole(UserRole role) => role.ToString().ToLowerInvariant();

    private sealed record RoleRepresentation(string Id, string Name);
}
