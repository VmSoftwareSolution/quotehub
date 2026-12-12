namespace QuoteHub.Domain.Entities;

public sealed class QuotePaymentAttachmentEntity
{
    public required Guid Id { get; set; }

    public required Guid PaymentId { get; set; }

    public required string FileName { get; set; }

    public required string StorageKey { get; set; }

    public required string ContentType { get; set; }

    public required long SizeBytes { get; set; }

    public required DateTimeOffset CreatedAt { get; set; }
}
