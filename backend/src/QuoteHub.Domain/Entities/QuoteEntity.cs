using QuoteHub.Domain.Enums;

namespace QuoteHub.Domain.Entities;

public sealed class QuoteEntity
{
    public required Guid Id { get; set; }

    public required Guid TenantId { get; set; }

    public required int Number { get; set; }

    public required Guid ClientId { get; set; }

    public required Guid QuoteReasonId { get; set; }

    public required string IssueCity { get; set; }

    public required DateOnly IssueDate { get; set; }

    public required decimal Amount { get; set; }

    public required string Description { get; set; }

    public DateOnly? PeriodStart { get; set; }

    public DateOnly? PeriodEnd { get; set; }

    public string? ContractReference { get; set; }

    public WithholdingOption? WithholdingOption { get; set; }

    public required QuoteStatus Status { get; set; }

    public required int Version { get; set; }

    public Guid? IdempotencyKey { get; set; }

    public required List<QuotePaymentEntity> Payments { get; set; }

    public required List<QuoteStatusChangeEntity> StatusChanges { get; set; }

    public required DateTimeOffset CreatedAt { get; set; }

    public required DateTimeOffset UpdatedAt { get; set; }
}
