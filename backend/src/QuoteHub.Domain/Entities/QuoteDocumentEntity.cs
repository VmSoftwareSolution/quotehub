namespace QuoteHub.Domain.Entities;

public sealed class QuoteDocumentEntity
{
    public required Guid QuoteId { get; set; }

    public required string FileName { get; set; }

    public required string StorageKey { get; set; }

    public required string ContentType { get; set; }

    public required long SizeBytes { get; set; }

    public required DateTimeOffset CreatedAt { get; set; }
}
