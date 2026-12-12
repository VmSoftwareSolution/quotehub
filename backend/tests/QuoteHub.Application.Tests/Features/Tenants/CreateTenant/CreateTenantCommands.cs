using QuoteHub.Application.Features.Tenants.CreateTenant.Commands;
using QuoteHub.Application.Features.Tenants.CreateTenant.Dtos;
using QuoteHub.Domain.Enums;

namespace QuoteHub.Application.Tests.Features.Tenants.CreateTenant;

internal static class CreateTenantCommands
{
    public static CreateTenantCommand Juridica() => new(new CreateTenantRequestDto
    {
        PersonType = PersonType.Juridica,
        DisplayName = "Acme",
        LegalName = "Acme S.A.S.",
        DocumentType = DocumentType.NIT,
        DocumentNumber = "800197268",
        VerificationDigit = 4,
        RequireApprovalForPdf = true,
        Admin = new InitialAdminDto
        {
            DocumentNumber = "79111222",
            FullName = "Carlos Gómez",
            Email = "carlos@acme.co",
            TemporaryPassword = "Temporal123*",
        },
    });

    public static CreateTenantCommand Natural() => new(new CreateTenantRequestDto
    {
        PersonType = PersonType.Natural,
        DisplayName = "Ana Pérez",
        DocumentType = DocumentType.CC,
        DocumentNumber = "1020304050",
        Admin = new InitialAdminDto
        {
            Email = "ana@correo.co",
            TemporaryPassword = "Temporal123*",
        },
    });
}
