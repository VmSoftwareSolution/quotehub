using QuoteHub.Domain.Enums;

namespace QuoteHub.Domain.Entities;

public sealed class QuoteStatusChangeEntity
{
    public required Guid Id { get; set; }

    public required Guid QuoteId { get; set; }

    public QuoteStatus? FromStatus { get; set; }

    public required QuoteStatus ToStatus { get; set; }

    public string? Note { get; set; }

    public required Guid ChangedByUserId { get; set; }

    public required string ChangedBy { get; set; }

    public required DateTimeOffset ChangedAt { get; set; }
}
