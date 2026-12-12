using QuoteHub.Domain.Entities;
using QuoteHub.Domain.Enums;

namespace QuoteHub.Application.Interfaces;

public interface ITenantUserRepository
{
    Task<IReadOnlyList<TenantUserEntity>> ListByTenantAsync(Guid tenantId, CancellationToken cancellationToken);

    Task<PagedEntities<TenantUserEntity>> ListAsync(UserListCriteria criteria, CancellationToken cancellationToken);

    Task<TenantUserEntity?> FindByIdAsync(Guid tenantId, Guid userId, CancellationToken cancellationToken);

    Task<TenantUserEntity?> FindByEmailAsync(Guid tenantId, string email, CancellationToken cancellationToken);

    Task<TenantUserEntity?> FindActiveByIdentityAsync(Guid tenantId, string identityId, CancellationToken cancellationToken);

    Task<UserRole?> FindActiveRoleAsync(Guid tenantId, string identityId, CancellationToken cancellationToken);

    Task<IReadOnlyList<WorkspaceMembership>> ListActiveWorkspacesAsync(string identityId, CancellationToken cancellationToken);

    Task<IReadOnlyList<TenantUserEntity>> ListPendingPasswordChangeAsync(string identityId, CancellationToken cancellationToken);

    Task<IReadOnlyList<string>> ListIdentitiesActiveInOtherTenantsAsync(
        Guid tenantId, IReadOnlyList<string> identityIds, CancellationToken cancellationToken);

    void Add(TenantUserEntity user);
}
