using QuoteHub.Application.Common.Responses;
using QuoteHub.Application.Features.Users.GetUser.Dtos;
using QuoteHub.Domain.Entities;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Features.Users.GetUser.Mappers;

public static class GetUserMapper
{
    public static ResultDto<UserDetailDto> ToResult(this TenantUserEntity user) =>
        ResultDto<UserDetailDto>.Success(ToUserDetail(user), Message.UserRetrieved);

    private static UserDetailDto ToUserDetail(TenantUserEntity user) => new()
    {
        Id = user.Id,
        TenantId = user.TenantId,
        DocumentNumber = user.DocumentNumber,
        FullName = user.FullName,
        Email = user.Email,
        Role = user.Role,
        MustChangePassword = user.MustChangePassword,
        IsActive = user.IsActive,
        CreatedAt = user.CreatedAt,
    };
}
