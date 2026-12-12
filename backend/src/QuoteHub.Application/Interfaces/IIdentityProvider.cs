namespace QuoteHub.Application.Interfaces;

public interface IIdentityProvider
{
    Task<ProvisionedIdentity> ProvisionUserAsync(NewIdentityUser user, CancellationToken cancellationToken);

    Task DeleteUserAsync(string identityId, CancellationToken cancellationToken);

    Task SetUsersEnabledAsync(IReadOnlyList<string> identityIds, bool enabled, CancellationToken cancellationToken);
}
