namespace QuoteHub.Application.Features.Quotes.ApproveQuote.Dtos;

public sealed record ApproveQuoteRequestDto
{
    public required int Version { get; init; }

    public string? Note { get; init; }
}
