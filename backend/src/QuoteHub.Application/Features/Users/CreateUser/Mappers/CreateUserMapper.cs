using QuoteHub.Application.Common.Responses;
using QuoteHub.Application.Features.Users.CreateUser.Dtos;
using QuoteHub.Application.Interfaces;
using QuoteHub.Domain.Entities;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Features.Users.CreateUser.Mappers;

public static class CreateUserMapper
{
    public static string ToNormalizedEmail(this CreateUserRequestDto dto) => dto.Email.Trim().ToLowerInvariant();

    public static NewIdentityUser ToNewIdentityUser(this CreateUserRequestDto dto) => new()
    {
        Email = dto.ToNormalizedEmail(),
        FullName = dto.FullName.Trim(),
        TemporaryPassword = dto.TemporaryPassword,
        Role = dto.Role,
    };

    public static TenantUserEntity ToTenantUserEntity(
        this CreateUserRequestDto dto, Guid tenantId, ProvisionedIdentity identity, DateTimeOffset now) => new()
    {
        Id = Guid.CreateVersion7(now),
        TenantId = tenantId,
        IdentityId = identity.IdentityId,
        DocumentNumber = dto.DocumentNumber.Trim(),
        FullName = dto.FullName.Trim(),
        Email = dto.ToNormalizedEmail(),
        Role = dto.Role,
        MustChangePassword = identity.IsNew,
        IsActive = true,
        CreatedAt = now,
    };

    public static ResultDto<CreateUserResponseDto> ToResult(TenantUserEntity user, ProvisionedIdentity identity) =>
        ResultDto<CreateUserResponseDto>.Success(
            new CreateUserResponseDto(user.Id, HasExistingAccount: !identity.IsNew),
            Message.UserCreated);
}
