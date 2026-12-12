using QuoteHub.Domain.Enums;

namespace QuoteHub.Application.Features.BillingProfiles.GetBillingProfile.Dtos;

public sealed record BillingIssuerDto
{
    public required PersonType PersonType { get; init; }

    public required string DisplayName { get; init; }

    public string? LegalName { get; init; }

    public required DocumentType DocumentType { get; init; }

    public required string DocumentNumber { get; init; }

    public int? VerificationDigit { get; init; }
}
