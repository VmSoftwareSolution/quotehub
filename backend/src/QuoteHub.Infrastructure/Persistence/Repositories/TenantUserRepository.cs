using Microsoft.EntityFrameworkCore;
using QuoteHub.Application.Interfaces;
using QuoteHub.Domain.Entities;

namespace QuoteHub.Infrastructure.Persistence.Repositories;

internal sealed class TenantUserRepository(QuoteHubDbContext dbContext) : ITenantUserRepository
{
    private readonly QuoteHubDbContext _dbContext = dbContext;

    public async Task<IReadOnlyList<TenantUserEntity>> ListByTenantAsync(Guid tenantId, CancellationToken cancellationToken) =>
        await _dbContext.Users.Where(u => u.TenantId == tenantId).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<WorkspaceMembership>> ListActiveWorkspacesAsync(string identityId, CancellationToken cancellationToken) =>
        await ActiveMemberships()
            .Where(m => m.User.IdentityId == identityId)
            .OrderBy(m => m.Tenant.DisplayName)
            .ThenBy(m => m.Tenant.Id)
            .Select(m => new WorkspaceMembership(m.Tenant.Id, m.Tenant.DisplayName, m.Tenant.LegalName, m.User.Role))
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<TenantUserEntity>> ListPendingPasswordChangeAsync(string identityId, CancellationToken cancellationToken) =>
        await _dbContext.Users.Where(u => u.IdentityId == identityId && u.MustChangePassword).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<string>> ListIdentitiesActiveInOtherTenantsAsync(
        Guid tenantId, IReadOnlyList<string> identityIds, CancellationToken cancellationToken)
    {
        var candidates = identityIds.ToArray();

        return await ActiveMemberships()
            .Where(m => m.User.TenantId != tenantId && candidates.Contains(m.User.IdentityId))
            .Select(m => m.User.IdentityId)
            .Distinct()
            .ToListAsync(cancellationToken);
    }

    public void Add(TenantUserEntity user) => _dbContext.Users.Add(user);

    private IQueryable<ActiveMembership> ActiveMemberships() =>
        _dbContext.Users.AsNoTracking()
            .Where(u => u.IsActive)
            .Join(
                _dbContext.Tenants.AsNoTracking().Where(t => t.IsActive),
                user => user.TenantId,
                tenant => tenant.Id,
                (user, tenant) => new ActiveMembership { User = user, Tenant = tenant });

    private sealed class ActiveMembership
    {
        public required TenantUserEntity User { get; init; }

        public required TenantEntity Tenant { get; init; }
    }
}
