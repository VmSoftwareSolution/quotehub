using QuoteHub.Domain.Enums;

namespace QuoteHub.Domain.Entities;

public sealed class TenantEntity
{
    public required Guid Id { get; set; }

    public required PersonType PersonType { get; set; }

    public required string DisplayName { get; set; }

    public string? LegalName { get; set; }

    public required DocumentType DocumentType { get; set; }

    public required string DocumentNumber { get; set; }

    public int? VerificationDigit { get; set; }

    public required List<TenantRutEntity> Ruts { get; set; }

    public required bool RequireApprovalForPdf { get; set; }

    public required bool IsActive { get; set; }

    public required DateTimeOffset CreatedAt { get; set; }
}
