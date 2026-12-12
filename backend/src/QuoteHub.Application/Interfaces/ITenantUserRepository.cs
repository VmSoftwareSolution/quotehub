using QuoteHub.Domain.Entities;

namespace QuoteHub.Application.Interfaces;

public interface ITenantUserRepository
{
    Task<IReadOnlyList<TenantUserEntity>> ListByTenantAsync(Guid tenantId, CancellationToken cancellationToken);

    Task<IReadOnlyList<WorkspaceMembership>> ListActiveWorkspacesAsync(string identityId, CancellationToken cancellationToken);

    Task<IReadOnlyList<TenantUserEntity>> ListPendingPasswordChangeAsync(string identityId, CancellationToken cancellationToken);

    Task<IReadOnlyList<string>> ListIdentitiesActiveInOtherTenantsAsync(
        Guid tenantId, IReadOnlyList<string> identityIds, CancellationToken cancellationToken);

    void Add(TenantUserEntity user);
}
