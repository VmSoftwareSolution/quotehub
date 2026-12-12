using QuoteHub.Domain.Entities;

namespace QuoteHub.Application.Interfaces;

public interface IQuoteRepository
{
    Task<PagedEntities<QuoteListItem>> ListAsync(QuoteListCriteria criteria, CancellationToken cancellationToken);

    Task<QuoteEntity?> FindByIdAsync(Guid tenantId, Guid quoteId, CancellationToken cancellationToken);

    Task<QuoteEntity?> FindByIdempotencyKeyAsync(Guid tenantId, Guid idempotencyKey, CancellationToken cancellationToken);

    Task<int> NextNumberAsync(Guid tenantId, CancellationToken cancellationToken);

    void Add(QuoteEntity quote);
}
