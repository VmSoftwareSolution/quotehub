using QuoteHub.Domain.Enums;

namespace QuoteHub.Application.Features.Quotes.ListQuotes.Dtos;

public sealed record QuoteSummaryDto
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

    public required decimal Balance { get; init; }

    public required QuoteStatus Status { get; init; }

    public required DateTimeOffset CreatedAt { get; init; }
}
