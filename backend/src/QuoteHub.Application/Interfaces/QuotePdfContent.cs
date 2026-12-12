using QuoteHub.Domain.Entities;
using QuoteHub.Domain.Enums;

namespace QuoteHub.Application.Interfaces;

public sealed record QuotePdfContent
{
    public required bool IsDraft { get; init; }

    public required bool IsNaturalPerson { get; init; }

    public required string Number { get; init; }

    public required string IssueCity { get; init; }

    public required DateOnly IssueDate { get; init; }

    public required QuotePdfParty Issuer { get; init; }

    public required QuotePdfParty Client { get; init; }

    public required TenantBillingProfileEntity Profile { get; init; }

    public string? ClientContact { get; init; }

    public required decimal Amount { get; init; }

    public required string AmountInWords { get; init; }

    public required string Description { get; init; }

    public DateOnly? PeriodStart { get; init; }

    public DateOnly? PeriodEnd { get; init; }

    public string? ContractReference { get; init; }

    public WithholdingOption? WithholdingOption { get; init; }
}
