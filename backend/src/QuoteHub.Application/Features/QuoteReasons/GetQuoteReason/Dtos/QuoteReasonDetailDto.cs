namespace QuoteHub.Application.Features.QuoteReasons.GetQuoteReason.Dtos;

public sealed record QuoteReasonDetailDto
{
    public required Guid Id { get; init; }

    public required Guid TenantId { get; init; }

    public required string Name { get; init; }

    public required string Abbreviation { get; init; }

    public required string Description { get; init; }

    public required bool IsActive { get; init; }

    public required DateTimeOffset CreatedAt { get; init; }
}
