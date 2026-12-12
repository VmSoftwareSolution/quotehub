using QuoteHub.Domain.Enums;

namespace QuoteHub.Application.Features.Quotes.ApproveQuote.Dtos;

public sealed record ApproveQuoteResponseDto(Guid QuoteId, QuoteStatus Status, int Version);
