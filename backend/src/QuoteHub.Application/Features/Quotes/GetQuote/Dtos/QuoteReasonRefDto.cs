namespace QuoteHub.Application.Features.Quotes.GetQuote.Dtos;

public sealed record QuoteReasonRefDto
{
    public required Guid Id { get; init; }

    public required string Name { get; init; }

    public required string Abbreviation { get; init; }

    public required bool IsActive { get; init; }
}
