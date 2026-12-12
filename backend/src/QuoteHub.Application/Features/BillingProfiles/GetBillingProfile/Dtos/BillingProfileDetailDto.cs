using QuoteHub.Domain.Enums;

namespace QuoteHub.Application.Features.BillingProfiles.GetBillingProfile.Dtos;

public sealed record BillingProfileDetailDto
{
    public string? DocumentIssuePlace { get; init; }

    public required string EconomicActivities { get; init; }

    public required string TaxRegime { get; init; }

    public required string Address { get; init; }

    public required string City { get; init; }

    public required string Phone { get; init; }

    public required string Email { get; init; }

    public required string BankName { get; init; }

    public required BankAccountType BankAccountType { get; init; }

    public required string BankAccountNumber { get; init; }

    public required string Declarations { get; init; }

    public required DateTimeOffset UpdatedAt { get; init; }
}
