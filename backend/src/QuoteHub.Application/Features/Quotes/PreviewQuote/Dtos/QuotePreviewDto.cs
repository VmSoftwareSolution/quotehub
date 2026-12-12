namespace QuoteHub.Application.Features.Quotes.PreviewQuote.Dtos;

public sealed record QuotePreviewDto
{
    public required string ContentType { get; init; }

    public required IReadOnlyList<byte[]> Pages { get; init; }
}
