using Microsoft.EntityFrameworkCore;
using QuoteHub.Application.Interfaces;
using QuoteHub.Domain.Entities;

namespace QuoteHub.Infrastructure.Persistence.Repositories;

internal sealed class TenantBillingProfileRepository(QuoteHubDbContext dbContext) : ITenantBillingProfileRepository
{
    private readonly QuoteHubDbContext _dbContext = dbContext;

    public Task<TenantBillingProfileEntity?> FindAsync(Guid tenantId, CancellationToken cancellationToken) =>
        _dbContext.BillingProfiles.SingleOrDefaultAsync(p => p.TenantId == tenantId, cancellationToken);

    public void Add(TenantBillingProfileEntity profile) => _dbContext.BillingProfiles.Add(profile);
}
