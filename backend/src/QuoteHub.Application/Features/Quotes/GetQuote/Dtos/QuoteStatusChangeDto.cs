using QuoteHub.Domain.Enums;

namespace QuoteHub.Application.Features.Quotes.GetQuote.Dtos;

public sealed record QuoteStatusChangeDto
{
    public QuoteStatus? FromStatus { get; init; }

    public required QuoteStatus ToStatus { get; init; }

    public string? Note { get; init; }

    public required string ChangedBy { get; init; }

    public required DateTimeOffset ChangedAt { get; init; }
}
