using Microsoft.EntityFrameworkCore;
using QuoteHub.Application.Interfaces;
using QuoteHub.Domain.Entities;

namespace QuoteHub.Infrastructure.Persistence.Repositories;

internal sealed class QuoteRepository(QuoteHubDbContext dbContext) : IQuoteRepository
{
    private readonly QuoteHubDbContext _dbContext = dbContext;

    public async Task<PagedEntities<QuoteListItem>> ListAsync(QuoteListCriteria criteria, CancellationToken cancellationToken)
    {
        var rows = Filtered(criteria);

        var totalCount = await rows.CountAsync(cancellationToken);
        var page = await Sorted(rows, criteria)
            .ThenBy(r => r.Quote.Id)
            .Skip(criteria.Page.Skip)
            .Take(criteria.Page.PageSize)
            .Select(r => new QuoteListItem
            {
                Id = r.Quote.Id,
                Number = r.Quote.Number,
                ClientId = r.Quote.ClientId,
                ClientName = r.ClientName,
                QuoteReasonName = r.QuoteReasonName,
                QuoteReasonAbbreviation = r.QuoteReasonAbbreviation,
                IssueDate = r.Quote.IssueDate,
                Amount = r.Quote.Amount,
                PaidAmount = r.Quote.Payments.Sum(p => p.Amount),
                Status = r.Quote.Status,
                CreatedAt = r.Quote.CreatedAt,
            })
            .ToListAsync(cancellationToken);

        return new PagedEntities<QuoteListItem>(page, totalCount);
    }

    public Task<QuoteEntity?> FindByIdAsync(Guid tenantId, Guid quoteId, CancellationToken cancellationToken) =>
        _dbContext.Quotes
            .Include(q => q.Payments).ThenInclude(p => p.Attachments)
            .Include(q => q.StatusChanges)
            .AsSplitQuery()
            .SingleOrDefaultAsync(q => q.TenantId == tenantId && q.Id == quoteId, cancellationToken);

    public Task<QuoteEntity?> FindByIdempotencyKeyAsync(Guid tenantId, Guid idempotencyKey, CancellationToken cancellationToken) =>
        _dbContext.Quotes.AsNoTracking().SingleOrDefaultAsync(q => q.TenantId == tenantId && q.IdempotencyKey == idempotencyKey, cancellationToken);

    public async Task<int> NextNumberAsync(Guid tenantId, CancellationToken cancellationToken) =>
        (await _dbContext.Quotes.Where(q => q.TenantId == tenantId).MaxAsync(q => (int?)q.Number, cancellationToken) ?? 0) + 1;

    public void Add(QuoteEntity quote) => _dbContext.Quotes.Add(quote);

    private IQueryable<QuoteRow> Filtered(QuoteListCriteria criteria)
    {
        var rows =
            from quote in _dbContext.Quotes.AsNoTracking()
            join client in _dbContext.Clients on quote.ClientId equals client.Id
            join quoteReason in _dbContext.QuoteReasons on quote.QuoteReasonId equals quoteReason.Id
            where quote.TenantId == criteria.TenantId
            select new QuoteRow
            {
                Quote = quote,
                ClientName = client.Name,
                QuoteReasonName = quoteReason.Name,
                QuoteReasonAbbreviation = quoteReason.Abbreviation,
            };

        if (criteria.Search is { } search)
        {
            var pattern = LikePattern.Contains(search.Text);
            rows = rows.Where(r =>
                (search.Number != null && r.Quote.Number == search.Number)
                || (search.Amount != null && r.Quote.Amount == search.Amount)
                || (search.IssueDate != null && r.Quote.IssueDate == search.IssueDate)
                || EF.Functions.ILike(r.ClientName, pattern)
                || EF.Functions.ILike(r.Quote.Description, pattern)
                || EF.Functions.ILike(r.QuoteReasonName, pattern)
                || EF.Functions.ILike(r.QuoteReasonAbbreviation, pattern));
        }

        if (criteria.Status is { } status)
        {
            rows = rows.Where(r => r.Quote.Status == status);
        }

        if (criteria.ClientId is { } clientId)
        {
            rows = rows.Where(r => r.Quote.ClientId == clientId);
        }

        if (criteria.QuoteReasonId is { } quoteReasonId)
        {
            rows = rows.Where(r => r.Quote.QuoteReasonId == quoteReasonId);
        }

        if (criteria.IssuedFrom is { } issuedFrom)
        {
            rows = rows.Where(r => r.Quote.IssueDate >= issuedFrom);
        }

        if (criteria.IssuedTo is { } issuedTo)
        {
            rows = rows.Where(r => r.Quote.IssueDate <= issuedTo);
        }

        if (criteria.AmountMin is { } amountMin)
        {
            rows = rows.Where(r => r.Quote.Amount >= amountMin);
        }

        if (criteria.AmountMax is { } amountMax)
        {
            rows = rows.Where(r => r.Quote.Amount <= amountMax);
        }

        return rows;
    }

    private static IOrderedQueryable<QuoteRow> Sorted(IQueryable<QuoteRow> rows, QuoteListCriteria criteria) =>
        criteria.SortBy switch
        {
            QuoteSortField.IssueDate => rows.OrderBy(r => r.Quote.IssueDate, criteria.SortOrder).ThenByDescending(r => r.Quote.Number),
            QuoteSortField.Client => rows.OrderBy(r => r.ClientName, criteria.SortOrder).ThenByDescending(r => r.Quote.Number),
            QuoteSortField.Amount => rows.OrderBy(r => r.Quote.Amount, criteria.SortOrder),
            QuoteSortField.Status => rows.OrderBy(r => r.Quote.Status, criteria.SortOrder).ThenByDescending(r => r.Quote.Number),
            QuoteSortField.CreatedAt => rows.OrderBy(r => r.Quote.CreatedAt, criteria.SortOrder),
            _ => rows.OrderBy(r => r.Quote.Number, criteria.SortOrder),
        };

    private sealed record QuoteRow
    {
        public required QuoteEntity Quote { get; init; }

        public required string ClientName { get; init; }

        public required string QuoteReasonName { get; init; }

        public required string QuoteReasonAbbreviation { get; init; }
    }
}
