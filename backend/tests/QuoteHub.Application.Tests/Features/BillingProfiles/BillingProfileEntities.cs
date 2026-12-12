using QuoteHub.Domain.Entities;
using QuoteHub.Domain.Enums;

namespace QuoteHub.Application.Tests.Features.BillingProfiles;

internal static class BillingProfileEntities
{
    public static readonly DateTimeOffset UpdatedAt = new(2026, 11, 20, 15, 0, 0, TimeSpan.Zero);

    public static readonly DateTimeOffset Now = new(2026, 12, 12, 10, 30, 0, TimeSpan.Zero);

    public static TenantBillingProfileEntity Existing(Guid tenantId) => new()
    {
        TenantId = tenantId,
        DocumentIssuePlace = "Bogotá",
        EconomicActivities = "6201",
        TaxRegime = "No responsable de IVA",
        Address = "Calle 1 # 2-3",
        City = "Bogotá",
        Phone = "3000000000",
        Email = "antes@acme.co",
        BankName = "Banco Uno",
        BankAccountType = BankAccountType.Ahorros,
        BankAccountNumber = "000111222",
        Declarations = "Declaración anterior.",
        UpdatedAt = UpdatedAt,
    };
}
