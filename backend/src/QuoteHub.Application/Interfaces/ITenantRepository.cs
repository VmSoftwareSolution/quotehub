using QuoteHub.Domain.Entities;
using QuoteHub.Domain.Enums;

namespace QuoteHub.Application.Interfaces;

public interface ITenantRepository
{
    Task<bool> ExistsByDocumentAsync(DocumentType documentType, string documentNumber, CancellationToken cancellationToken);

    Task<PagedEntities<TenantEntity>> ListAsync(TenantListCriteria criteria, CancellationToken cancellationToken);

    Task<TenantEntity?> FindByIdAsync(Guid tenantId, CancellationToken cancellationToken);

    Task<PersonType?> FindPersonTypeAsync(Guid tenantId, CancellationToken cancellationToken);

    void Add(TenantEntity tenant);
}
