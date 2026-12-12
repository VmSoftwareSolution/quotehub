namespace QuoteHub.Application.Interfaces;

public sealed record QuoteSearch
{
    public required string Text { get; init; }

    public int? Number { get; init; }

    public decimal? Amount { get; init; }

    public DateOnly? IssueDate { get; init; }
}
