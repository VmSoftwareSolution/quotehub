using QuoteHub.Domain.Entities;

namespace QuoteHub.Application.Interfaces;

public interface ITenantBillingProfileRepository
{
    Task<TenantBillingProfileEntity?> FindAsync(Guid tenantId, CancellationToken cancellationToken);

    void Add(TenantBillingProfileEntity profile);
}
