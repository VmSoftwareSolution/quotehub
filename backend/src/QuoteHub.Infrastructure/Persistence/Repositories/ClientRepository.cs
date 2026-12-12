using Microsoft.EntityFrameworkCore;
using QuoteHub.Application.Interfaces;
using QuoteHub.Domain.Entities;
using QuoteHub.Infrastructure.Persistence.Configurations;
using QuoteHub.Infrastructure.Security;

namespace QuoteHub.Infrastructure.Persistence.Repositories;

internal sealed class ClientRepository(QuoteHubDbContext dbContext, SensitiveDataProtector protector) : IClientRepository
{
    private readonly QuoteHubDbContext _dbContext = dbContext;
    private readonly SensitiveDataProtector _protector = protector;

    public async Task<PagedEntities<ClientEntity>> ListAsync(ClientListCriteria criteria, CancellationToken cancellationToken)
    {
        var clients = Filtered(criteria);

        var totalCount = await clients.CountAsync(cancellationToken);
        var page = await Sorted(clients, criteria)
            .ThenBy(c => c.Id)
            .Skip(criteria.Page.Skip)
            .Take(criteria.Page.PageSize)
            .ToListAsync(cancellationToken);

        return new PagedEntities<ClientEntity>(page, totalCount);
    }

    public Task<ClientEntity?> FindByIdAsync(Guid tenantId, Guid clientId, CancellationToken cancellationToken) =>
        _dbContext.Clients.SingleOrDefaultAsync(c => c.TenantId == tenantId && c.Id == clientId, cancellationToken);

    public Task<bool> IsDocumentTakenAsync(ClientEntity client, CancellationToken cancellationToken)
    {
        var documentHash = _protector.ComputeLookupHash(client.DocumentNumber);

        return _dbContext.Clients.AsNoTracking().AnyAsync(
            c => c.TenantId == client.TenantId
                && c.Id != client.Id
                && c.DocumentType == client.DocumentType
                && EF.Property<string>(c, ClientConfiguration.DocumentHashProperty) == documentHash,
            cancellationToken);
    }

    public void Add(ClientEntity client) => _dbContext.Clients.Add(client);

    private IQueryable<ClientEntity> Filtered(ClientListCriteria criteria)
    {
        var clients = _dbContext.Clients.AsNoTracking().Where(c => c.TenantId == criteria.TenantId);

        if (criteria.Search is { } search)
        {
            var pattern = LikePattern.Contains(search);
            var documentHash = _protector.ComputeLookupHash(search);
            clients = clients.Where(c =>
                EF.Functions.ILike(c.Name, pattern)
                || EF.Functions.ILike(c.City, pattern)
                || (c.ContactName != null && EF.Functions.ILike(c.ContactName, pattern))
                || EF.Property<string>(c, ClientConfiguration.DocumentHashProperty) == documentHash);
        }

        if (criteria.IsActive is { } isActive)
        {
            clients = clients.Where(c => c.IsActive == isActive);
        }

        return clients;
    }

    private static IOrderedQueryable<ClientEntity> Sorted(IQueryable<ClientEntity> clients, ClientListCriteria criteria) =>
        criteria.SortBy switch
        {
            ClientSortField.City => clients.OrderBy(c => c.City, criteria.SortOrder).ThenBy(c => c.Name),
            ClientSortField.Status => clients.OrderBy(c => c.IsActive, criteria.SortOrder).ThenBy(c => c.Name),
            ClientSortField.CreatedAt => clients.OrderBy(c => c.CreatedAt, criteria.SortOrder),
            _ => clients.OrderBy(c => c.Name, criteria.SortOrder),
        };
}
