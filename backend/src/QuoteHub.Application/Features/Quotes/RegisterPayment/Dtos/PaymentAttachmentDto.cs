namespace QuoteHub.Application.Features.Quotes.RegisterPayment.Dtos;

public sealed record PaymentAttachmentDto
{
    public required string FileName { get; init; }

    public required string ContentType { get; init; }

    public required byte[] Content { get; init; }
}
