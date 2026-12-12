using QuoteHub.Domain.Enums;

namespace QuoteHub.Application.Features.Quotes.GetQuote.Dtos;

public sealed record QuoteClientDto
{
    public required Guid Id { get; init; }

    public required string Name { get; init; }

    public required DocumentType DocumentType { get; init; }

    public required string DocumentNumber { get; init; }

    public int? VerificationDigit { get; init; }

    public required string City { get; init; }

    public required bool IsActive { get; init; }
}
