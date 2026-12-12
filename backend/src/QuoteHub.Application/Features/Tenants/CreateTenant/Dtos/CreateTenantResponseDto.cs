namespace QuoteHub.Application.Features.Tenants.CreateTenant.Dtos;

public sealed record CreateTenantResponseDto(Guid TenantId, Guid AdminUserId, bool AdminHasExistingAccount);
