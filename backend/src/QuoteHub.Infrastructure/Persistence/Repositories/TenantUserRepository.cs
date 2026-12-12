using QuoteHub.Application.Interfaces;
using QuoteHub.Domain.Entities;

namespace QuoteHub.Infrastructure.Persistence.Repositories;

internal sealed class TenantUserRepository(QuoteHubDbContext dbContext) : ITenantUserRepository
{
    private readonly QuoteHubDbContext _dbContext = dbContext;

    public void Add(TenantUserEntity user) => _dbContext.Users.Add(user);
}
