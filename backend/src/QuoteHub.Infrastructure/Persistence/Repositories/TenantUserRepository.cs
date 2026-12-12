using Microsoft.EntityFrameworkCore;
using QuoteHub.Application.Interfaces;
using QuoteHub.Domain.Entities;
using QuoteHub.Domain.Enums;

namespace QuoteHub.Infrastructure.Persistence.Repositories;

internal sealed class TenantUserRepository(QuoteHubDbContext dbContext) : ITenantUserRepository
{
    private readonly QuoteHubDbContext _dbContext = dbContext;

    public async Task<IReadOnlyList<TenantUserEntity>> ListByTenantAsync(Guid tenantId, CancellationToken cancellationToken) =>
        await _dbContext.Users.Where(u => u.TenantId == tenantId).ToListAsync(cancellationToken);

    public async Task<PagedEntities<TenantUserEntity>> ListAsync(UserListCriteria criteria, CancellationToken cancellationToken)
    {
        var users = Filtered(criteria);

        var totalCount = await users.CountAsync(cancellationToken);
        var page = await Sorted(users, criteria)
            .ThenBy(u => u.Id)
            .Skip(criteria.Page.Skip)
            .Take(criteria.Page.PageSize)
            .ToListAsync(cancellationToken);

        return new PagedEntities<TenantUserEntity>(page, totalCount);
    }

    public Task<TenantUserEntity?> FindByIdAsync(Guid tenantId, Guid userId, CancellationToken cancellationToken) =>
        _dbContext.Users.SingleOrDefaultAsync(u => u.TenantId == tenantId && u.Id == userId, cancellationToken);

    public Task<TenantUserEntity?> FindByEmailAsync(Guid tenantId, string email, CancellationToken cancellationToken) =>
        _dbContext.Users.AsNoTracking().SingleOrDefaultAsync(u => u.TenantId == tenantId && u.Email == email, cancellationToken);

    public Task<TenantUserEntity?> FindActiveByIdentityAsync(Guid tenantId, string identityId, CancellationToken cancellationToken) =>
        ActiveMemberships()
            .Where(m => m.Tenant.Id == tenantId && m.User.IdentityId == identityId)
            .Select(m => m.User)
            .SingleOrDefaultAsync(cancellationToken);

    public Task<UserRole?> FindActiveRoleAsync(Guid tenantId, string identityId, CancellationToken cancellationToken) =>
        ActiveMemberships()
            .Where(m => m.Tenant.Id == tenantId && m.User.IdentityId == identityId)
            .Select(m => (UserRole?)m.User.Role)
            .SingleOrDefaultAsync(cancellationToken);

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

    private IQueryable<TenantUserEntity> Filtered(UserListCriteria criteria)
    {
        var users = _dbContext.Users.AsNoTracking().Where(u => u.TenantId == criteria.TenantId);

        if (criteria.Search is { } search)
        {
            var pattern = LikePattern.Contains(search);
            users = users.Where(u => EF.Functions.ILike(u.FullName, pattern) || EF.Functions.ILike(u.Email, pattern));
        }

        if (criteria.Role is { } role)
        {
            users = users.Where(u => u.Role == role);
        }

        if (criteria.IsActive is { } isActive)
        {
            users = users.Where(u => u.IsActive == isActive);
        }

        return users;
    }

    private static IOrderedQueryable<TenantUserEntity> Sorted(IQueryable<TenantUserEntity> users, UserListCriteria criteria) =>
        criteria.SortBy switch
        {
            UserSortField.Name => users.OrderBy(u => u.FullName, criteria.SortOrder),
            UserSortField.Email => users.OrderBy(u => u.Email, criteria.SortOrder),
            UserSortField.Role => users.OrderBy(u => u.Role, criteria.SortOrder).ThenBy(u => u.FullName),
            UserSortField.Status => users.OrderBy(u => u.IsActive, criteria.SortOrder).ThenBy(u => u.FullName),
            _ => users.OrderBy(u => u.CreatedAt, criteria.SortOrder),
        };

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
