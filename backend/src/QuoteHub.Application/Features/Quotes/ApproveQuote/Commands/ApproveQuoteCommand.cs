using QuoteHub.Application.Abstractions.Messaging;
using QuoteHub.Application.Common.Responses;
using QuoteHub.Application.Features.Quotes.ApproveQuote.Dtos;

namespace QuoteHub.Application.Features.Quotes.ApproveQuote.Commands;

public sealed record ApproveQuoteCommand(Guid TenantId, Guid QuoteId, string IdentityId, ApproveQuoteRequestDto Approval)
    : IRequest<ResultDto<ApproveQuoteResponseDto>>;
