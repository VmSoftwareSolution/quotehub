using QuoteHub.Domain.Entities;

namespace QuoteHub.Application.Interfaces;

public interface ITenantUserRepository
{
    Task<IReadOnlyList<TenantUserEntity>> ListByTenantAsync(Guid tenantId, CancellationToken cancellationToken);

    void Add(TenantUserEntity user);
}
