using QuoteHub.Application.Abstractions.Messaging;
using QuoteHub.Application.Common.Responses;
using QuoteHub.Application.Features.BillingProfiles.GetBillingProfile.Dtos;

namespace QuoteHub.Application.Features.BillingProfiles.GetBillingProfile.Queries;

public sealed record GetBillingProfileQuery(Guid TenantId) : IRequest<ResultDto<BillingProfileDto>>;
