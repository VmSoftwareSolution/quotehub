namespace QuoteHub.Application.Features.Quotes.RegisterPayment.Dtos;

public sealed record RegisterPaymentRequestDto
{
    public required decimal Amount { get; init; }

    public required DateOnly PaidOn { get; init; }

    public string? Note { get; init; }

    public required int Version { get; init; }

    public required IReadOnlyList<PaymentAttachmentDto> Attachments { get; init; }
}
