using QuoteHub.Application.Abstractions.Messaging;
using QuoteHub.Application.Common.Responses;
using QuoteHub.Application.Features.Quotes.UpdateQuote.Dtos;

namespace QuoteHub.Application.Features.Quotes.UpdateQuote.Commands;

public sealed record UpdateQuoteCommand(Guid TenantId, Guid QuoteId, string IdentityId, UpdateQuoteRequestDto Quote) : IRequest<ResultDto<UpdateQuoteResponseDto>>;
