using QuoteHub.Domain.Entities;

namespace QuoteHub.Application.Interfaces;

public interface IQuoteReasonRepository
{
    Task<PagedEntities<QuoteReasonEntity>> ListAsync(QuoteReasonListCriteria criteria, CancellationToken cancellationToken);

    Task<QuoteReasonEntity?> FindByIdAsync(Guid tenantId, Guid quoteReasonId, CancellationToken cancellationToken);

    Task<bool> IsNameTakenAsync(QuoteReasonEntity quoteReason, CancellationToken cancellationToken);

    Task<bool> IsAbbreviationTakenAsync(QuoteReasonEntity quoteReason, CancellationToken cancellationToken);

    void Add(QuoteReasonEntity quoteReason);
}
