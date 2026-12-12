namespace QuoteHub.Application.Features.Quotes.GetQuote.Dtos;

public sealed record QuotePaymentAttachmentDto
{
    public required Guid Id { get; init; }

    public required string FileName { get; init; }

    public required string ContentType { get; init; }

    public required long SizeBytes { get; init; }
}
