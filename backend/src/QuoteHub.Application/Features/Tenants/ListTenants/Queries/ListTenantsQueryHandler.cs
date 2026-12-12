using QuoteHub.Application.Abstractions.Messaging;
using QuoteHub.Application.Common.Pagination;
using QuoteHub.Application.Common.Responses;
using QuoteHub.Application.Features.Tenants.ListTenants.Dtos;
using QuoteHub.Application.Features.Tenants.ListTenants.Mappers;
using QuoteHub.Application.Interfaces;

namespace QuoteHub.Application.Features.Tenants.ListTenants.Queries;

public sealed class ListTenantsQueryHandler(ITenantRepository tenantRepository)
    : IRequestHandler<ListTenantsQuery, ResultDto<PagedResultDto<TenantSummaryDto>>>
{
    private readonly ITenantRepository _tenantRepository = tenantRepository;

    public async Task<ResultDto<PagedResultDto<TenantSummaryDto>>> Handle(ListTenantsQuery request, CancellationToken cancellationToken)
    {
        var criteria = request.Filter.ToCriteria();

        var tenants = await _tenantRepository.ListAsync(criteria, cancellationToken);

        return tenants.ToResult(criteria);
    }
}
