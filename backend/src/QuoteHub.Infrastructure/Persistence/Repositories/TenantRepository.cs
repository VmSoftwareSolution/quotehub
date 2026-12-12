using Microsoft.EntityFrameworkCore;
using QuoteHub.Application.Interfaces;
using QuoteHub.Domain.Entities;
using QuoteHub.Domain.Enums;
using QuoteHub.Infrastructure.Persistence.Configurations;
using QuoteHub.Infrastructure.Security;

namespace QuoteHub.Infrastructure.Persistence.Repositories;

internal sealed class TenantRepository(QuoteHubDbContext dbContext, SensitiveDataProtector protector) : ITenantRepository
{
    private const int _documentSortWidth = 20;

    private readonly QuoteHubDbContext _dbContext = dbContext;
    private readonly SensitiveDataProtector _protector = protector;

    public Task<bool> ExistsByDocumentAsync(DocumentType documentType, string documentNumber, CancellationToken cancellationToken)
    {
        var documentHash = _protector.ComputeLookupHash(documentNumber);

        return _dbContext.Tenants.AnyAsync(
            t => t.DocumentType == documentType && EF.Property<string>(t, TenantConfiguration.DocumentHashProperty) == documentHash,
            cancellationToken);
    }

    public Task<PagedEntities<TenantEntity>> ListAsync(TenantListCriteria criteria, CancellationToken cancellationToken)
    {
        var tenants = FilteredInDatabase(criteria);

        return NeedsDecryptedDocuments(criteria)
            ? ListDecryptedAsync(tenants, criteria, cancellationToken)
            : ListInDatabaseAsync(tenants, criteria, cancellationToken);
    }

    public Task<TenantEntity?> FindByIdAsync(Guid tenantId, CancellationToken cancellationToken) =>
        _dbContext.Tenants.Include(t => t.Ruts).SingleOrDefaultAsync(t => t.Id == tenantId, cancellationToken);

    public Task<PersonType?> FindPersonTypeAsync(Guid tenantId, CancellationToken cancellationToken) =>
        _dbContext.Tenants
            .Where(t => t.Id == tenantId)
            .Select(t => (PersonType?)t.PersonType)
            .SingleOrDefaultAsync(cancellationToken);

    public void Add(TenantEntity tenant) => _dbContext.Tenants.Add(tenant);

    private static bool NeedsDecryptedDocuments(TenantListCriteria criteria) =>
        criteria.DocumentNumber is not null || criteria.SortBy == TenantSortField.DocumentNumber;

    private IQueryable<TenantEntity> FilteredInDatabase(TenantListCriteria criteria)
    {
        var tenants = _dbContext.Tenants.AsNoTracking();

        if (criteria.Name is { } name)
        {
            var pattern = $"%{EscapeLikePattern(name)}%";
            tenants = tenants.Where(t =>
                EF.Functions.ILike(t.DisplayName, pattern) || (t.LegalName != null && EF.Functions.ILike(t.LegalName, pattern)));
        }

        if (criteria.IsActive is { } isActive)
        {
            tenants = tenants.Where(t => t.IsActive == isActive);
        }

        return tenants;
    }

    private static async Task<PagedEntities<TenantEntity>> ListInDatabaseAsync(
        IQueryable<TenantEntity> tenants, TenantListCriteria criteria, CancellationToken cancellationToken)
    {
        var totalCount = await tenants.CountAsync(cancellationToken);
        var page = await Sorted(tenants, criteria)
            .ThenBy(t => t.Id)
            .Skip(criteria.Page.Skip)
            .Take(criteria.Page.PageSize)
            .ToListAsync(cancellationToken);

        return new PagedEntities<TenantEntity>(page, totalCount);
    }

    private static async Task<PagedEntities<TenantEntity>> ListDecryptedAsync(
        IQueryable<TenantEntity> tenants, TenantListCriteria criteria, CancellationToken cancellationToken)
    {
        var decrypted = await tenants.ToListAsync(cancellationToken);
        var matching = decrypted
            .Where(t => criteria.DocumentNumber is null || t.DocumentNumber.Contains(criteria.DocumentNumber, StringComparison.Ordinal))
            .ToList();
        var page = Sorted(matching.AsQueryable(), criteria)
            .ThenBy(t => t.Id)
            .Skip(criteria.Page.Skip)
            .Take(criteria.Page.PageSize)
            .ToList();

        return new PagedEntities<TenantEntity>(page, matching.Count);
    }

    private static IOrderedQueryable<TenantEntity> Sorted(IQueryable<TenantEntity> tenants, TenantListCriteria criteria) =>
        criteria.SortBy switch
        {
            TenantSortField.Name => tenants.OrderBy(t => t.DisplayName, criteria.SortOrder),
            TenantSortField.Status => tenants.OrderBy(t => t.IsActive, criteria.SortOrder).ThenBy(t => t.DisplayName),
            TenantSortField.DocumentNumber => tenants.OrderBy(t => t.DocumentNumber.PadLeft(_documentSortWidth, '0'), criteria.SortOrder),
            _ => tenants.OrderBy(t => t.CreatedAt, criteria.SortOrder),
        };

    private static string EscapeLikePattern(string value) =>
        value.Replace(@"\", @"\\", StringComparison.Ordinal)
            .Replace("%", @"\%", StringComparison.Ordinal)
            .Replace("_", @"\_", StringComparison.Ordinal);
}
