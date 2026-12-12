namespace QuoteHub.Application.Features.QuoteReasons.CreateQuoteReason.Dtos;

public sealed record CreateQuoteReasonRequestDto
{
    public required string Name { get; init; }

    public required string Abbreviation { get; init; }

    public required string Description { get; init; }
}
