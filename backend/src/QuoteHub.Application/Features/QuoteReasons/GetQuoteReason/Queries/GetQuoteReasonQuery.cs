using QuoteHub.Application.Abstractions.Messaging;
using QuoteHub.Application.Common.Responses;
using QuoteHub.Application.Features.QuoteReasons.GetQuoteReason.Dtos;

namespace QuoteHub.Application.Features.QuoteReasons.GetQuoteReason.Queries;

public sealed record GetQuoteReasonQuery(Guid TenantId, Guid QuoteReasonId) : IRequest<ResultDto<QuoteReasonDetailDto>>;
