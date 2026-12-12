using QuoteHub.Application.Abstractions.Messaging;
using QuoteHub.Application.Common.Responses;
using QuoteHub.Application.Features.BillingProfiles.GetBillingProfile.Dtos;
using QuoteHub.Application.Features.BillingProfiles.GetBillingProfile.Mappers;
using QuoteHub.Application.Interfaces;
using QuoteHub.Domain.Entities;
using QuoteHub.Domain.Exceptions;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Features.BillingProfiles.GetBillingProfile.Queries;

public sealed class GetBillingProfileQueryHandler(ITenantRepository tenantRepository, ITenantBillingProfileRepository billingProfileRepository)
    : IRequestHandler<GetBillingProfileQuery, ResultDto<BillingProfileDto>>
{
    private readonly ITenantRepository _tenantRepository = tenantRepository;
    private readonly ITenantBillingProfileRepository _billingProfileRepository = billingProfileRepository;

    public async Task<ResultDto<BillingProfileDto>> Handle(GetBillingProfileQuery request, CancellationToken cancellationToken)
    {
        var tenant = await GetTenantAsync(request.TenantId, cancellationToken);
        var profile = await _billingProfileRepository.FindAsync(request.TenantId, cancellationToken);

        return GetBillingProfileMapper.ToResult(tenant, profile);
    }

    private async Task<TenantEntity> GetTenantAsync(Guid tenantId, CancellationToken cancellationToken) =>
        await _tenantRepository.FindByIdAsync(tenantId, cancellationToken)
            ?? throw new NotFoundException(ErrorCode.BillingProfileTenantNotFound, Message.BillingProfileTenantNotFound);
}
