using QuoteHub.Domain.Enums;

namespace QuoteHub.Application.Features.Quotes.ChangeQuoteStatus.Dtos;

public sealed record ChangeQuoteStatusRequestDto
{
    public required QuoteStatus Status { get; init; }

    public required int Version { get; init; }

    public string? Note { get; init; }
}
