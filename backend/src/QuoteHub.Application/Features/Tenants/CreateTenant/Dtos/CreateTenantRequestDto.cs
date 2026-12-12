using QuoteHub.Domain.Enums;

namespace QuoteHub.Application.Features.Tenants.CreateTenant.Dtos;

public sealed record CreateTenantRequestDto
{
    public required PersonType PersonType { get; init; }

    public required string DisplayName { get; init; }

    public string? LegalName { get; init; }

    public required DocumentType DocumentType { get; init; }

    public required string DocumentNumber { get; init; }

    public int? VerificationDigit { get; init; }

    public IReadOnlyList<string>? Ruts { get; init; }

    public bool RequireApprovalForPdf { get; init; }

    public required InitialAdminDto Admin { get; init; }
}
