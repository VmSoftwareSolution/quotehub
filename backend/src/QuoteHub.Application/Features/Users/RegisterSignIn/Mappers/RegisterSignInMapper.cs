using QuoteHub.Application.Common.Responses;
using QuoteHub.Application.Features.Users.RegisterSignIn.Dtos;
using QuoteHub.Domain.Entities;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Features.Users.RegisterSignIn.Mappers;

public static class RegisterSignInMapper
{
    public static void MarkPasswordChanged(this IReadOnlyList<TenantUserEntity> memberships)
    {
        foreach (var membership in memberships)
        {
            membership.MustChangePassword = false;
        }
    }

    public static ResultDto<RegisterSignInResponseDto> ToResult(IReadOnlyList<TenantUserEntity> updated) =>
        ResultDto<RegisterSignInResponseDto>.Success(
            new RegisterSignInResponseDto(PasswordChangeRegistered: updated.Count > 0),
            Message.SignInRegistered);
}
