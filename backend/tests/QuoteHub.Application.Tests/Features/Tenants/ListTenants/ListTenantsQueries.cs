using QuoteHub.Application.Features.Tenants.ListTenants.Dtos;
using QuoteHub.Application.Features.Tenants.ListTenants.Queries;
using QuoteHub.Domain.Entities;
using QuoteHub.Domain.Enums;

namespace QuoteHub.Application.Tests.Features.Tenants.ListTenants;

internal static class ListTenantsQueries
{
    public static readonly DateTimeOffset CreatedAt = new(2026, 12, 12, 10, 0, 0, TimeSpan.Zero);

    public static ListTenantsQuery Default() => new(new ListTenantsRequestDto());

    public static ListTenantsQuery Page(int? page, int? pageSize) =>
        new(new ListTenantsRequestDto { Page = page, PageSize = pageSize });

    public static ListTenantsQuery With(ListTenantsRequestDto filter) => new(filter);

    public static TenantEntity Acme() => new()
    {
        Id = Guid.CreateVersion7(CreatedAt),
        PersonType = PersonType.Juridica,
        DisplayName = "Acme",
        LegalName = "Acme S.A.S.",
        DocumentType = DocumentType.NIT,
        DocumentNumber = "800197268",
        VerificationDigit = 4,
        Ruts = [],
        RequireApprovalForPdf = true,
        IsActive = true,
        CreatedAt = CreatedAt,
    };
}
