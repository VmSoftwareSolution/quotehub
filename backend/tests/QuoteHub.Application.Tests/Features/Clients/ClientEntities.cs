using QuoteHub.Domain.Entities;
using QuoteHub.Domain.Enums;

namespace QuoteHub.Application.Tests.Features.Clients;

internal static class ClientEntities
{
    public static readonly DateTimeOffset CreatedAt = new(2026, 12, 1, 9, 0, 0, TimeSpan.Zero);

    public static readonly Guid TenantId = Guid.CreateVersion7(CreatedAt);

    public const string Nit = "900123456";

    public const int NitVerificationDigit = 8;

    public static ClientEntity Acme() => new()
    {
        Id = Guid.CreateVersion7(CreatedAt),
        TenantId = TenantId,
        Name = "Acme S.A.S.",
        DocumentType = DocumentType.NIT,
        DocumentNumber = Nit,
        VerificationDigit = NitVerificationDigit,
        Address = "Calle 10 # 20-30",
        City = "Bogotá",
        ContactName = "Laura Pérez",
        ContactEmail = "tesoreria@acme.co",
        ContactPhone = "3001234567",
        IsActive = true,
        CreatedAt = CreatedAt,
    };
}
