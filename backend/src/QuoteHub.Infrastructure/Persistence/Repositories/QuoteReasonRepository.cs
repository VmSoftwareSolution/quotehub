using Microsoft.EntityFrameworkCore;
using QuoteHub.Application.Interfaces;
using QuoteHub.Domain.Entities;

namespace QuoteHub.Infrastructure.Persistence.Repositories;

internal sealed class QuoteReasonRepository(QuoteHubDbContext dbContext) : IQuoteReasonRepository
{
    private readonly QuoteHubDbContext _dbContext = dbContext;

    public async Task<PagedEntities<QuoteReasonEntity>> ListAsync(QuoteReasonListCriteria criteria, CancellationToken cancellationToken)
    {
        var quoteReasons = Filtered(criteria);

        var totalCount = await quoteReasons.CountAsync(cancellationToken);
        var page = await Sorted(quoteReasons, criteria)
            .ThenBy(r => r.Id)
            .Skip(criteria.Page.Skip)
            .Take(criteria.Page.PageSize)
            .ToListAsync(cancellationToken);

        return new PagedEntities<QuoteReasonEntity>(page, totalCount);
    }

    public Task<QuoteReasonEntity?> FindByIdAsync(Guid tenantId, Guid quoteReasonId, CancellationToken cancellationToken) =>
        _dbContext.QuoteReasons.SingleOrDefaultAsync(r => r.TenantId == tenantId && r.Id == quoteReasonId, cancellationToken);

    public Task<bool> IsNameTakenAsync(QuoteReasonEntity quoteReason, CancellationToken cancellationToken) =>
        OthersInTenant(quoteReason).AnyAsync(r => r.Name.ToLower() == quoteReason.Name.ToLower(), cancellationToken);

    public Task<bool> IsAbbreviationTakenAsync(QuoteReasonEntity quoteReason, CancellationToken cancellationToken) =>
        OthersInTenant(quoteReason).AnyAsync(r => r.Abbreviation == quoteReason.Abbreviation, cancellationToken);

    public void Add(QuoteReasonEntity quoteReason) => _dbContext.QuoteReasons.Add(quoteReason);

    private IQueryable<QuoteReasonEntity> OthersInTenant(QuoteReasonEntity quoteReason) =>
        _dbContext.QuoteReasons.AsNoTracking().Where(r => r.TenantId == quoteReason.TenantId && r.Id != quoteReason.Id);

    private IQueryable<QuoteReasonEntity> Filtered(QuoteReasonListCriteria criteria)
    {
        var quoteReasons = _dbContext.QuoteReasons.AsNoTracking().Where(r => r.TenantId == criteria.TenantId);

        if (criteria.Search is { } search)
        {
            var pattern = LikePattern.Contains(search);
            quoteReasons = quoteReasons.Where(r =>
                EF.Functions.ILike(r.Name, pattern)
                || EF.Functions.ILike(r.Abbreviation, pattern)
                || EF.Functions.ILike(r.Description, pattern));
        }

        if (criteria.IsActive is { } isActive)
        {
            quoteReasons = quoteReasons.Where(r => r.IsActive == isActive);
        }

        return quoteReasons;
    }

    private static IOrderedQueryable<QuoteReasonEntity> Sorted(IQueryable<QuoteReasonEntity> quoteReasons, QuoteReasonListCriteria criteria) =>
        criteria.SortBy switch
        {
            QuoteReasonSortField.Abbreviation => quoteReasons.OrderBy(r => r.Abbreviation, criteria.SortOrder),
            QuoteReasonSortField.Status => quoteReasons.OrderBy(r => r.IsActive, criteria.SortOrder).ThenBy(r => r.Name),
            QuoteReasonSortField.CreatedAt => quoteReasons.OrderBy(r => r.CreatedAt, criteria.SortOrder),
            _ => quoteReasons.OrderBy(r => r.Name, criteria.SortOrder),
        };
}
