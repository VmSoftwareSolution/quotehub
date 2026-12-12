using QuoteHub.Application.Abstractions.Messaging;
using QuoteHub.Application.Common.Responses;
using QuoteHub.Application.Features.Quotes.ChangeQuoteStatus.Dtos;

namespace QuoteHub.Application.Features.Quotes.ChangeQuoteStatus.Commands;

public sealed record ChangeQuoteStatusCommand(Guid TenantId, Guid QuoteId, string IdentityId, ChangeQuoteStatusRequestDto Change)
    : IRequest<ResultDto<ChangeQuoteStatusResponseDto>>;
