using QuoteHub.Application.Common.Responses;
using QuoteHub.Application.Features.Users.UpdateUser.Dtos;
using QuoteHub.Domain.Entities;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Features.Users.UpdateUser.Mappers;

public static class UpdateUserMapper
{
    public static void ApplyTo(this UpdateUserRequestDto dto, TenantUserEntity user)
    {
        user.DocumentNumber = dto.DocumentNumber.Trim();
        user.FullName = dto.FullName.Trim();
        user.Role = dto.Role;
        user.IsActive = dto.IsActive;
    }

    public static bool ChangesActivation(this UpdateUserRequestDto dto, TenantUserEntity user) => dto.IsActive != user.IsActive;

    public static bool ChangesAccessOf(this UpdateUserRequestDto dto, TenantUserEntity user) =>
        dto.ChangesActivation(user) || dto.Role != user.Role;

    public static bool IsSameIdentityAs(this TenantUserEntity user, string identityId) =>
        string.Equals(user.IdentityId, identityId, StringComparison.Ordinal);

    public static IReadOnlyList<string> ToIdentityIds(this TenantUserEntity user) => [user.IdentityId];

    public static IReadOnlyList<string> WithoutActiveElsewhere(this IReadOnlyList<string> identityIds, IReadOnlyList<string> activeElsewhere) =>
        identityIds.Except(activeElsewhere).ToList();

    public static ResultDto<UpdateUserResponseDto> ToResult(TenantUserEntity user) =>
        ResultDto<UpdateUserResponseDto>.Success(new UpdateUserResponseDto(user.Id), Message.UserUpdated);
}
