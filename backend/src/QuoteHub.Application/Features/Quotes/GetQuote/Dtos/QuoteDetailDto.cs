using QuoteHub.Domain.Enums;

namespace QuoteHub.Application.Features.Quotes.GetQuote.Dtos;

public sealed record QuoteDetailDto
{
    public required Guid Id { get; init; }

    public required Guid TenantId { get; init; }

    public required int Number { get; init; }

    public required int Version { get; init; }

    public required QuoteStatus Status { get; init; }

    public required QuoteClientDto Client { get; init; }

    public required QuoteReasonRefDto QuoteReason { get; init; }

    public required string IssueCity { get; init; }

    public required DateOnly IssueDate { get; init; }

    public required decimal Amount { get; init; }

    public required string AmountInWords { get; init; }

    public required string Description { get; init; }

    public DateOnly? PeriodStart { get; init; }

    public DateOnly? PeriodEnd { get; init; }

    public string? ContractReference { get; init; }

    public WithholdingOption? WithholdingOption { get; init; }

    public required decimal PaidAmount { get; init; }

    public required decimal Balance { get; init; }

    public required IReadOnlyList<QuotePaymentDto> Payments { get; init; }

    public required IReadOnlyList<QuoteStatusChangeDto> StatusHistory { get; init; }

    public required IReadOnlyList<QuoteStatus> AllowedTransitions { get; init; }

    public required bool CanEdit { get; init; }

    public required bool CanPreview { get; init; }

    public required bool CanApprove { get; init; }

    public required bool CanDownload { get; init; }

    public required bool CanRegisterPayment { get; init; }

    public required DateTimeOffset CreatedAt { get; init; }

    public required DateTimeOffset UpdatedAt { get; init; }
}
