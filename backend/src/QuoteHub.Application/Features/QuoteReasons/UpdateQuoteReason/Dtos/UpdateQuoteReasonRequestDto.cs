namespace QuoteHub.Application.Features.QuoteReasons.UpdateQuoteReason.Dtos;

public sealed record UpdateQuoteReasonRequestDto
{
    public required string Name { get; init; }

    public required string Abbreviation { get; init; }

    public required string Description { get; init; }

    public required bool IsActive { get; init; }
}
