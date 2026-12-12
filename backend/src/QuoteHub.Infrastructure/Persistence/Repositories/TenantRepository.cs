using Microsoft.EntityFrameworkCore;
using QuoteHub.Application.Interfaces;
using QuoteHub.Domain.Entities;
using QuoteHub.Domain.Enums;
using QuoteHub.Infrastructure.Persistence.Configurations;
using QuoteHub.Infrastructure.Security;

namespace QuoteHub.Infrastructure.Persistence.Repositories;

internal sealed class TenantRepository(QuoteHubDbContext dbContext, SensitiveDataProtector protector) : ITenantRepository
{
    private readonly QuoteHubDbContext _dbContext = dbContext;
    private readonly SensitiveDataProtector _protector = protector;

    public Task<bool> ExistsByDocumentAsync(DocumentType documentType, string documentNumber, CancellationToken cancellationToken)
    {
        var documentHash = _protector.ComputeLookupHash(documentNumber);

        return _dbContext.Tenants.AnyAsync(
            t => t.DocumentType == documentType && EF.Property<string>(t, TenantConfiguration.DocumentHashProperty) == documentHash,
            cancellationToken);
    }

    public void Add(TenantEntity tenant) => _dbContext.Tenants.Add(tenant);
}
