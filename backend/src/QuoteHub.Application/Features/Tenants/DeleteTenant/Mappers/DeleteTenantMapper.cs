using QuoteHub.Application.Common.Responses;
using QuoteHub.Application.Features.Tenants.DeleteTenant.Dtos;
using QuoteHub.Domain.Entities;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Features.Tenants.DeleteTenant.Mappers;

public static class DeleteTenantMapper
{
    public static void MarkInactive(this TenantEntity tenant, IReadOnlyList<TenantUserEntity> users)
    {
        tenant.IsActive = false;

        foreach (var user in users)
        {
            user.IsActive = false;
        }
    }

    public static IReadOnlyList<string> ToIdentityIds(this IReadOnlyList<TenantUserEntity> users) =>
        users.Select(u => u.IdentityId).Distinct().ToList();

    public static IReadOnlyList<string> WithoutActiveElsewhere(this IReadOnlyList<string> identityIds, IReadOnlyList<string> activeElsewhere) =>
        identityIds.Except(activeElsewhere).ToList();

    public static ResultDto<DeleteTenantResponseDto> ToResult(TenantEntity tenant) =>
        ResultDto<DeleteTenantResponseDto>.Success(new DeleteTenantResponseDto(tenant.Id), Message.TenantDeleted);
}
