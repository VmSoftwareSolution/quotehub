using QuoteHub.Domain.Entities;

namespace QuoteHub.Application.Interfaces;

public interface IClientRepository
{
    Task<PagedEntities<ClientEntity>> ListAsync(ClientListCriteria criteria, CancellationToken cancellationToken);

    Task<ClientEntity?> FindByIdAsync(Guid tenantId, Guid clientId, CancellationToken cancellationToken);

    Task<bool> IsDocumentTakenAsync(ClientEntity client, CancellationToken cancellationToken);

    void Add(ClientEntity client);
}
