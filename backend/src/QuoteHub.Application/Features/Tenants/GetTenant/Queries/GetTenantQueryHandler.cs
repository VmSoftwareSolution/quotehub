using QuoteHub.Application.Abstractions.Messaging;
using QuoteHub.Application.Common.Responses;
using QuoteHub.Application.Features.Tenants.GetTenant.Dtos;
using QuoteHub.Application.Features.Tenants.GetTenant.Mappers;
using QuoteHub.Application.Interfaces;
using QuoteHub.Domain.Entities;
using QuoteHub.Domain.Exceptions;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Features.Tenants.GetTenant.Queries;

public sealed class GetTenantQueryHandler(ITenantRepository tenantRepository) : IRequestHandler<GetTenantQuery, ResultDto<TenantDetailDto>>
{
    private readonly ITenantRepository _tenantRepository = tenantRepository;

    public async Task<ResultDto<TenantDetailDto>> Handle(GetTenantQuery request, CancellationToken cancellationToken)
    {
        var tenant = await GetTenantAsync(request.TenantId, cancellationToken);

        return tenant.ToResult();
    }

    private async Task<TenantEntity> GetTenantAsync(Guid tenantId, CancellationToken cancellationToken) =>
        await _tenantRepository.FindByIdAsync(tenantId, cancellationToken)
            ?? throw new NotFoundException(ErrorCode.TenantNotFound, Message.TenantNotFound);
}
