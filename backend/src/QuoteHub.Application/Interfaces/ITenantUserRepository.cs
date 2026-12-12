using QuoteHub.Domain.Entities;

namespace QuoteHub.Application.Interfaces;

public interface ITenantUserRepository
{
    void Add(TenantUserEntity user);
}
