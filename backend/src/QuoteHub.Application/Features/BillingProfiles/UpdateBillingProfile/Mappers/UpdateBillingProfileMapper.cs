using QuoteHub.Application.Common.Responses;
using QuoteHub.Application.Features.BillingProfiles.UpdateBillingProfile.Dtos;
using QuoteHub.Domain.Entities;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Features.BillingProfiles.UpdateBillingProfile.Mappers;

public static class UpdateBillingProfileMapper
{
    public static TenantBillingProfileEntity ToBillingProfileEntity(this UpdateBillingProfileRequestDto dto, Guid tenantId, DateTimeOffset now) => new()
    {
        TenantId = tenantId,
        DocumentIssuePlace = NullIfBlank(dto.DocumentIssuePlace),
        EconomicActivities = dto.EconomicActivities.Trim(),
        TaxRegime = dto.TaxRegime.Trim(),
        Address = dto.Address.Trim(),
        City = dto.City.Trim(),
        Phone = dto.Phone.Trim(),
        Email = dto.Email.Trim().ToLowerInvariant(),
        BankName = dto.BankName.Trim(),
        BankAccountType = dto.BankAccountType,
        BankAccountNumber = dto.BankAccountNumber.Trim(),
        Declarations = dto.Declarations.Trim(),
        UpdatedAt = now,
    };

    public static void ApplyTo(this UpdateBillingProfileRequestDto dto, TenantBillingProfileEntity profile, DateTimeOffset now)
    {
        var updated = dto.ToBillingProfileEntity(profile.TenantId, now);

        profile.DocumentIssuePlace = updated.DocumentIssuePlace;
        profile.EconomicActivities = updated.EconomicActivities;
        profile.TaxRegime = updated.TaxRegime;
        profile.Address = updated.Address;
        profile.City = updated.City;
        profile.Phone = updated.Phone;
        profile.Email = updated.Email;
        profile.BankName = updated.BankName;
        profile.BankAccountType = updated.BankAccountType;
        profile.BankAccountNumber = updated.BankAccountNumber;
        profile.Declarations = updated.Declarations;
        profile.UpdatedAt = updated.UpdatedAt;
    }

    public static ResultDto<UpdateBillingProfileResponseDto> ToResult(Guid tenantId) =>
        ResultDto<UpdateBillingProfileResponseDto>.Success(new UpdateBillingProfileResponseDto(tenantId), Message.BillingProfileSaved);

    private static string? NullIfBlank(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
