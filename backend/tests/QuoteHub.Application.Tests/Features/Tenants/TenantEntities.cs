using QuoteHub.Domain.Entities;
using QuoteHub.Domain.Enums;

namespace QuoteHub.Application.Tests.Features.Tenants;

internal static class TenantEntities
{
    public static readonly DateTimeOffset CreatedAt = new(2026, 12, 1, 9, 0, 0, TimeSpan.Zero);

    public static TenantEntity Acme(params string[] ruts)
    {
        var tenantId = Guid.CreateVersion7(CreatedAt);

        return new TenantEntity
        {
            Id = tenantId,
            PersonType = PersonType.Juridica,
            DisplayName = "Acme",
            LegalName = "Acme S.A.S.",
            DocumentType = DocumentType.NIT,
            DocumentNumber = "800197268",
            VerificationDigit = 4,
            Ruts = [.. ruts.Select(rut => new TenantRutEntity { Id = Guid.CreateVersion7(CreatedAt), TenantId = tenantId, Rut = rut, CreatedAt = CreatedAt })],
            RequireApprovalForPdf = false,
            IsActive = true,
            CreatedAt = CreatedAt,
        };
    }

    public static TenantUserEntity Admin(TenantEntity tenant, string identityId) => new()
    {
        Id = Guid.CreateVersion7(CreatedAt),
        TenantId = tenant.Id,
        IdentityId = identityId,
        DocumentNumber = "79111222",
        FullName = "Carlos Gómez",
        Email = $"{identityId}@acme.co",
        Role = UserRole.Admin,
        MustChangePassword = true,
        IsActive = tenant.IsActive,
        CreatedAt = CreatedAt,
    };
}
