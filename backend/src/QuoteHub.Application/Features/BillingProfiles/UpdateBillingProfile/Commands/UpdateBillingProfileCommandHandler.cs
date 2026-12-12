using QuoteHub.Application.Abstractions.Messaging;
using QuoteHub.Application.Common.Responses;
using QuoteHub.Application.Features.BillingProfiles.UpdateBillingProfile.Dtos;
using QuoteHub.Application.Features.BillingProfiles.UpdateBillingProfile.Mappers;
using QuoteHub.Application.Interfaces;

namespace QuoteHub.Application.Features.BillingProfiles.UpdateBillingProfile.Commands;

public sealed class UpdateBillingProfileCommandHandler(
    ITenantBillingProfileRepository billingProfileRepository,
    IUnitOfWork unitOfWork,
    TimeProvider timeProvider) : IRequestHandler<UpdateBillingProfileCommand, ResultDto<UpdateBillingProfileResponseDto>>
{
    private readonly ITenantBillingProfileRepository _billingProfileRepository = billingProfileRepository;
    private readonly IUnitOfWork _unitOfWork = unitOfWork;
    private readonly TimeProvider _timeProvider = timeProvider;

    public async Task<ResultDto<UpdateBillingProfileResponseDto>> Handle(UpdateBillingProfileCommand request, CancellationToken cancellationToken)
    {
        var now = _timeProvider.GetUtcNow();

        await CreateOrUpdateProfileAsync(request, now, cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return UpdateBillingProfileMapper.ToResult(request.TenantId);
    }

    private async Task CreateOrUpdateProfileAsync(UpdateBillingProfileCommand request, DateTimeOffset now, CancellationToken cancellationToken)
    {
        var profile = await _billingProfileRepository.FindAsync(request.TenantId, cancellationToken);

        if (profile is null)
        {
            _billingProfileRepository.Add(request.Profile.ToBillingProfileEntity(request.TenantId, now));
            return;
        }

        request.Profile.ApplyTo(profile, now);
    }
}
