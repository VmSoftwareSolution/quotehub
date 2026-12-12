using QuoteHub.Application.Abstractions.Messaging;
using QuoteHub.Application.Common.Responses;
using QuoteHub.Application.Features.BillingProfiles.UpdateBillingProfile.Dtos;

namespace QuoteHub.Application.Features.BillingProfiles.UpdateBillingProfile.Commands;

public sealed record UpdateBillingProfileCommand(Guid TenantId, UpdateBillingProfileRequestDto Profile)
    : IRequest<ResultDto<UpdateBillingProfileResponseDto>>;
