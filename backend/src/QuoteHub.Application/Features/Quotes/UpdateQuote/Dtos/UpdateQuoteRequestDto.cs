using QuoteHub.Domain.Enums;

namespace QuoteHub.Application.Features.Quotes.UpdateQuote.Dtos;

public sealed record UpdateQuoteRequestDto
{
    public required Guid ClientId { get; init; }

    public required Guid QuoteReasonId { get; init; }

    public required string IssueCity { get; init; }

    public required DateOnly IssueDate { get; init; }

    public required decimal Amount { get; init; }

    public required string Description { get; init; }

    public DateOnly? PeriodStart { get; init; }

    public DateOnly? PeriodEnd { get; init; }

    public string? ContractReference { get; init; }

    public WithholdingOption? WithholdingOption { get; init; }

    public required int Version { get; init; }
}
