using QuoteHub.Domain.Enums;

namespace QuoteHub.Application.Interfaces;

public sealed record QuoteListItem
{
    public required Guid Id { get; init; }

    public required int Number { get; init; }

    public required Guid ClientId { get; init; }

    public required string ClientName { get; init; }

    public required string QuoteReasonName { get; init; }

    public required string QuoteReasonAbbreviation { get; init; }

    public required DateOnly IssueDate { get; init; }

    public required decimal Amount { get; init; }

    public required decimal PaidAmount { get; init; }

    public required QuoteStatus Status { get; init; }

    public required DateTimeOffset CreatedAt { get; init; }
}
