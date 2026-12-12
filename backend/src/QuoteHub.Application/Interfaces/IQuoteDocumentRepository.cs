using QuoteHub.Domain.Entities;

namespace QuoteHub.Application.Interfaces;

public interface IQuoteDocumentRepository
{
    Task<QuoteDocumentEntity?> FindAsync(Guid quoteId, CancellationToken cancellationToken);

    void Add(QuoteDocumentEntity document);
}
