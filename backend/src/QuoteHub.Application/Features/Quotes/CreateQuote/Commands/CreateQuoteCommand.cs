using QuoteHub.Application.Abstractions.Messaging;
using QuoteHub.Application.Common.Responses;
using QuoteHub.Application.Features.Quotes.CreateQuote.Dtos;

namespace QuoteHub.Application.Features.Quotes.CreateQuote.Commands;

public sealed record CreateQuoteCommand(Guid TenantId, string IdentityId, Guid? IdempotencyKey, CreateQuoteRequestDto Quote)
    : IRequest<ResultDto<CreateQuoteResponseDto>>;
