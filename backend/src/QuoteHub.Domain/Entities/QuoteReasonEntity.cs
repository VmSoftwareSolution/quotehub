namespace QuoteHub.Domain.Entities;

public sealed class QuoteReasonEntity
{
    public required Guid Id { get; set; }

    public required Guid TenantId { get; set; }

    public required string Name { get; set; }

    public required string Abbreviation { get; set; }

    public required string Description { get; set; }

    public required bool IsActive { get; set; }

    public required DateTimeOffset CreatedAt { get; set; }
}
