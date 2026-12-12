using Microsoft.EntityFrameworkCore;
using QuoteHub.Application.Interfaces;
using QuoteHub.Domain.Entities;

namespace QuoteHub.Infrastructure.Persistence.Repositories;

internal sealed class QuoteDocumentRepository(QuoteHubDbContext dbContext) : IQuoteDocumentRepository
{
    private readonly QuoteHubDbContext _dbContext = dbContext;

    public Task<QuoteDocumentEntity?> FindAsync(Guid quoteId, CancellationToken cancellationToken) =>
        _dbContext.QuoteDocuments.AsNoTracking().SingleOrDefaultAsync(d => d.QuoteId == quoteId, cancellationToken);

    public void Add(QuoteDocumentEntity document) => _dbContext.QuoteDocuments.Add(document);
}
