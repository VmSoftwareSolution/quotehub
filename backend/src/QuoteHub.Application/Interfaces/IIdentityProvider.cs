namespace QuoteHub.Application.Interfaces;

public interface IIdentityProvider
{
    Task<string> CreateUserAsync(NewIdentityUser user, CancellationToken cancellationToken);

    Task DeleteUserAsync(string identityId, CancellationToken cancellationToken);
}
