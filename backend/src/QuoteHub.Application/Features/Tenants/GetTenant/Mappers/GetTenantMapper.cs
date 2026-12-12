using QuoteHub.Application.Common.Responses;
using QuoteHub.Application.Features.Tenants.GetTenant.Dtos;
using QuoteHub.Domain.Entities;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Features.Tenants.GetTenant.Mappers;

public static class GetTenantMapper
{
    public static ResultDto<TenantDetailDto> ToResult(this TenantEntity tenant) =>
        ResultDto<TenantDetailDto>.Success(ToTenantDetail(tenant), Message.TenantRetrieved);

    private static TenantDetailDto ToTenantDetail(TenantEntity tenant) => new()
    {
        Id = tenant.Id,
        PersonType = tenant.PersonType,
        DisplayName = tenant.DisplayName,
        LegalName = tenant.LegalName,
        DocumentType = tenant.DocumentType,
        DocumentNumber = tenant.DocumentNumber,
        VerificationDigit = tenant.VerificationDigit,
        Ruts = tenant.Ruts.OrderBy(r => r.CreatedAt).ThenBy(r => r.Id).Select(r => r.Rut).ToList(),
        RequireApprovalForPdf = tenant.RequireApprovalForPdf,
        IsActive = tenant.IsActive,
        CreatedAt = tenant.CreatedAt,
    };
}
