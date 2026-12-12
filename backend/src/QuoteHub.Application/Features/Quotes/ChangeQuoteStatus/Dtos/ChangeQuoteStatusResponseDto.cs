using QuoteHub.Domain.Enums;

namespace QuoteHub.Application.Features.Quotes.ChangeQuoteStatus.Dtos;

public sealed record ChangeQuoteStatusResponseDto(Guid QuoteId, QuoteStatus Status);
