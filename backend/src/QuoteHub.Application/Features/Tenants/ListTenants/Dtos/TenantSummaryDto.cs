using QuoteHub.Domain.Enums;

namespace QuoteHub.Application.Features.Tenants.ListTenants.Dtos;

public sealed record TenantSummaryDto
{
    public required Guid Id { get; init; }

    public required PersonType PersonType { get; init; }

    public required string DisplayName { get; init; }

    public string? LegalName { get; init; }

    public required DocumentType DocumentType { get; init; }

    public required string DocumentNumber { get; init; }

    public int? VerificationDigit { get; init; }

    public required bool RequireApprovalForPdf { get; init; }

    public required bool IsActive { get; init; }

    public required DateTimeOffset CreatedAt { get; init; }
}
