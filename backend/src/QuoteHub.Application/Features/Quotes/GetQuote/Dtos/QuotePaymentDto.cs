namespace QuoteHub.Application.Features.Quotes.GetQuote.Dtos;

public sealed record QuotePaymentDto
{
    public required Guid Id { get; init; }

    public required decimal Amount { get; init; }

    public required DateOnly PaidOn { get; init; }

    public string? Note { get; init; }

    public required string RegisteredBy { get; init; }

    public required IReadOnlyList<QuotePaymentAttachmentDto> Attachments { get; init; }

    public required DateTimeOffset CreatedAt { get; init; }
}
