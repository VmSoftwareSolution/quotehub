using QuoteHub.Application.Common.Responses;
using QuoteHub.Application.Features.Users.DeleteUser.Dtos;
using QuoteHub.Domain.Entities;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Features.Users.DeleteUser.Mappers;

public static class DeleteUserMapper
{
    public static void MarkInactive(this TenantUserEntity user) => user.IsActive = false;

    public static bool IsSameIdentityAs(this TenantUserEntity user, string identityId) =>
        string.Equals(user.IdentityId, identityId, StringComparison.Ordinal);

    public static IReadOnlyList<string> ToIdentityIds(this TenantUserEntity user) => [user.IdentityId];

    public static IReadOnlyList<string> WithoutActiveElsewhere(this IReadOnlyList<string> identityIds, IReadOnlyList<string> activeElsewhere) =>
        identityIds.Except(activeElsewhere).ToList();

    public static ResultDto<DeleteUserResponseDto> ToResult(TenantUserEntity user) =>
        ResultDto<DeleteUserResponseDto>.Success(new DeleteUserResponseDto(user.Id), Message.UserDeleted);
}
