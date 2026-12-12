using QuoteHub.Application.Common.Responses;
using QuoteHub.Application.Features.BillingProfiles.GetBillingProfile.Dtos;
using QuoteHub.Domain.Entities;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Features.BillingProfiles.GetBillingProfile.Mappers;

public static class GetBillingProfileMapper
{
    public static ResultDto<BillingProfileDto> ToResult(TenantEntity tenant, TenantBillingProfileEntity? profile) =>
        ResultDto<BillingProfileDto>.Success(
            new BillingProfileDto { Issuer = ToIssuer(tenant), Profile = profile is null ? null : ToDetail(profile) },
            Message.BillingProfileRetrieved);

    private static BillingIssuerDto ToIssuer(TenantEntity tenant) => new()
    {
        PersonType = tenant.PersonType,
        DisplayName = tenant.DisplayName,
        LegalName = tenant.LegalName,
        DocumentType = tenant.DocumentType,
        DocumentNumber = tenant.DocumentNumber,
        VerificationDigit = tenant.VerificationDigit,
    };

    private static BillingProfileDetailDto ToDetail(TenantBillingProfileEntity profile) => new()
    {
        DocumentIssuePlace = profile.DocumentIssuePlace,
        EconomicActivities = profile.EconomicActivities,
        TaxRegime = profile.TaxRegime,
        Address = profile.Address,
        City = profile.City,
        Phone = profile.Phone,
        Email = profile.Email,
        BankName = profile.BankName,
        BankAccountType = profile.BankAccountType,
        BankAccountNumber = profile.BankAccountNumber,
        Declarations = profile.Declarations,
        UpdatedAt = profile.UpdatedAt,
    };
}
