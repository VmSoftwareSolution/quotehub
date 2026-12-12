using Microsoft.EntityFrameworkCore;
using QuoteHub.Application.Interfaces;
using QuoteHub.Domain.Entities;

namespace QuoteHub.Infrastructure.Persistence.Repositories;

internal sealed class TenantUserRepository(QuoteHubDbContext dbContext) : ITenantUserRepository
{
    private readonly QuoteHubDbContext _dbContext = dbContext;

    public async Task<IReadOnlyList<TenantUserEntity>> ListByTenantAsync(Guid tenantId, CancellationToken cancellationToken) =>
        await _dbContext.Users.Where(u => u.TenantId == tenantId).ToListAsync(cancellationToken);

    public void Add(TenantUserEntity user) => _dbContext.Users.Add(user);
}
