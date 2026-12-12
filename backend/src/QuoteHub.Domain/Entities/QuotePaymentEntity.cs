namespace QuoteHub.Domain.Entities;

public sealed class QuotePaymentEntity
{
    public required Guid Id { get; set; }

    public required Guid QuoteId { get; set; }

    public required decimal Amount { get; set; }

    public required DateOnly PaidOn { get; set; }

    public string? Note { get; set; }

    public required Guid RegisteredByUserId { get; set; }

    public required string RegisteredBy { get; set; }

    public Guid? IdempotencyKey { get; set; }

    public List<QuotePaymentAttachmentEntity> Attachments { get; set; } = [];

    public required DateTimeOffset CreatedAt { get; set; }
}
