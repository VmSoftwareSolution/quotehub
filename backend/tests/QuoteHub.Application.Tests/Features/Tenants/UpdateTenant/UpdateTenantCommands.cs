using QuoteHub.Application.Features.Tenants.UpdateTenant.Commands;
using QuoteHub.Application.Features.Tenants.UpdateTenant.Dtos;

namespace QuoteHub.Application.Tests.Features.Tenants.UpdateTenant;

internal static class UpdateTenantCommands
{
    public static UpdateTenantCommand Juridica(Guid tenantId) => new(tenantId, new UpdateTenantRequestDto
    {
        DisplayName = "Acme Colombia",
        LegalName = "Acme Colombia S.A.S.",
        Ruts = ["8001972684", "900123456"],
        RequireApprovalForPdf = true,
        IsActive = true,
    });

    public static UpdateTenantCommand Natural(Guid tenantId) => new(tenantId, new UpdateTenantRequestDto
    {
        DisplayName = "Ana Pérez",
        RequireApprovalForPdf = false,
        IsActive = true,
    });
}
