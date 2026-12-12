using QuoteHub.Domain.Enums;

namespace QuoteHub.Domain.Entities;

public sealed class TenantBillingProfileEntity
{
    public required Guid TenantId { get; set; }

    public string? DocumentIssuePlace { get; set; }

    public required string EconomicActivities { get; set; }

    public required string TaxRegime { get; set; }

    public required string Address { get; set; }

    public required string City { get; set; }

    public required string Phone { get; set; }

    public required string Email { get; set; }

    public required string BankName { get; set; }

    public required BankAccountType BankAccountType { get; set; }

    public required string BankAccountNumber { get; set; }

    public required string Declarations { get; set; }

    public required DateTimeOffset UpdatedAt { get; set; }
}
