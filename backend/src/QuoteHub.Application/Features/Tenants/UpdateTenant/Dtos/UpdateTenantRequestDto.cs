namespace QuoteHub.Application.Features.Tenants.UpdateTenant.Dtos;

public sealed record UpdateTenantRequestDto
{
    public required string DisplayName { get; init; }

    public string? LegalName { get; init; }

    public IReadOnlyList<string>? Ruts { get; init; }

    public required bool RequireApprovalForPdf { get; init; }

    public required bool IsActive { get; init; }
}
