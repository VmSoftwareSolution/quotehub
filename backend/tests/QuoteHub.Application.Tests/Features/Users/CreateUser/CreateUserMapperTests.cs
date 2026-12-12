using QuoteHub.Application.Features.Users.CreateUser.Mappers;
using QuoteHub.Application.Interfaces;

namespace QuoteHub.Application.Tests.Features.Users.CreateUser;

public class CreateUserMapperTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 12, 15, 30, 0, TimeSpan.Zero);

    [Fact]
    public void ToTenantUserEntity_TrimsFieldsAndLowercasesEmail()
    {
        var dto = CreateUserCommands.Vendedor().User;

        var user = dto.ToTenantUserEntity(TenantUserEntities.TenantId, new ProvisionedIdentity("kc-1", IsNew: true, WasDisabled: false), Now);

        Assert.Equal("1020304050", user.DocumentNumber);
        Assert.Equal("Laura Díaz", user.FullName);
        Assert.Equal("laura@acme.co", user.Email);
        Assert.Equal(TenantUserEntities.TenantId, user.TenantId);
        Assert.Equal("kc-1", user.IdentityId);
        Assert.Equal(Now, user.CreatedAt);
        Assert.True(user.IsActive);
        Assert.True(user.MustChangePassword);
    }

    [Fact]
    public void ToNewIdentityUser_NormalizesEmailAndName()
    {
        var identity = CreateUserCommands.Vendedor().User.ToNewIdentityUser();

        Assert.Equal("laura@acme.co", identity.Email);
        Assert.Equal("Laura Díaz", identity.FullName);
    }
}
