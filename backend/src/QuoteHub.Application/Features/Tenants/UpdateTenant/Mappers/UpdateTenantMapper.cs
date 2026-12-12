using QuoteHub.Application.Common.Responses;
using QuoteHub.Application.Features.Tenants.UpdateTenant.Dtos;
using QuoteHub.Domain.Entities;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Features.Tenants.UpdateTenant.Mappers;

public static class UpdateTenantMapper
{
    public static void ApplyTo(this UpdateTenantRequestDto dto, TenantEntity tenant, DateTimeOffset now)
    {
        tenant.DisplayName = dto.DisplayName.Trim();
        tenant.LegalName = NullIfBlank(dto.LegalName);
        tenant.RequireApprovalForPdf = dto.RequireApprovalForPdf;
        tenant.IsActive = dto.IsActive;
        ReplaceRuts(tenant, dto.Ruts, now);
    }

    public static bool ChangesActivation(this UpdateTenantRequestDto dto, TenantEntity tenant) => dto.IsActive != tenant.IsActive;

    public static void ApplyActivation(this IReadOnlyList<TenantUserEntity> users, bool isActive)
    {
        foreach (var user in users)
        {
            user.IsActive = isActive;
        }
    }

    public static IReadOnlyList<string> ToIdentityIds(this IReadOnlyList<TenantUserEntity> users) =>
        users.Select(u => u.IdentityId).Distinct().ToList();

    public static IReadOnlyList<string> WithoutActiveElsewhere(this IReadOnlyList<string> identityIds, IReadOnlyList<string> activeElsewhere) =>
        identityIds.Except(activeElsewhere).ToList();

    public static ResultDto<UpdateTenantResponseDto> ToResult(TenantEntity tenant) =>
        ResultDto<UpdateTenantResponseDto>.Success(new UpdateTenantResponseDto(tenant.Id), Message.TenantUpdated);

    private static void ReplaceRuts(TenantEntity tenant, IReadOnlyList<string>? ruts, DateTimeOffset now)
    {
        var requested = (ruts ?? []).Select(NullIfBlank).OfType<string>().ToList();

        tenant.Ruts.RemoveAll(existing => !requested.Contains(existing.Rut, StringComparer.Ordinal));

        var kept = tenant.Ruts.Select(r => r.Rut).ToHashSet(StringComparer.Ordinal);
        tenant.Ruts.AddRange(requested
            .Where(rut => !kept.Contains(rut))
            .Select(rut => new TenantRutEntity
            {
                Id = Guid.CreateVersion7(now),
                TenantId = tenant.Id,
                Rut = rut,
                CreatedAt = now,
            }));
    }

    private static string? NullIfBlank(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
