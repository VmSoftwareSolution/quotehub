using QuoteHub.Application.Features.Tenants.CreateTenant.Mappers;
using QuoteHub.Application.Interfaces;
using QuoteHub.Domain.Enums;

namespace QuoteHub.Application.Tests.Features.Tenants.CreateTenant;

public class CreateTenantMapperTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 12, 10, 0, 0, TimeSpan.Zero);
    private static readonly ProvisionedIdentity NewAccount = new("kc-123", IsNew: true, WasDisabled: false);

    [Fact]
    public void ToTenantEntity_CopiesFieldsAndCreatesActiveTenant()
    {
        var dto = CreateTenantCommands.Juridica().Tenant with { DisplayName = " Acme ", LegalName = " Acme S.A.S. ", Ruts = [" 8001972684 ", "900123456"] };

        var tenant = dto.ToTenantEntity(Now);

        Assert.NotEqual(Guid.Empty, tenant.Id);
        Assert.Equal(PersonType.Juridica, tenant.PersonType);
        Assert.Equal("Acme", tenant.DisplayName);
        Assert.Equal("Acme S.A.S.", tenant.LegalName);
        Assert.Equal(DocumentType.NIT, tenant.DocumentType);
        Assert.Equal("800197268", tenant.DocumentNumber);
        Assert.Equal(4, tenant.VerificationDigit);
        Assert.Equal(["8001972684", "900123456"], tenant.Ruts.Select(r => r.Rut));
        Assert.All(tenant.Ruts, r =>
        {
            Assert.Equal(tenant.Id, r.TenantId);
            Assert.NotEqual(Guid.Empty, r.Id);
            Assert.Equal(Now, r.CreatedAt);
        });
        Assert.True(tenant.RequireApprovalForPdf);
        Assert.True(tenant.IsActive);
        Assert.Equal(Now, tenant.CreatedAt);
    }

    [Fact]
    public void ToTenantEntity_BlankOptionalFields_AreStoredAsNull()
    {
        var tenant = (CreateTenantCommands.Natural().Tenant with { LegalName = "  " }).ToTenantEntity(Now);

        Assert.Null(tenant.LegalName);
        Assert.Empty(tenant.Ruts);
    }

    [Fact]
    public void ToTenantEntity_SkipsBlankRuts()
    {
        var tenant = (CreateTenantCommands.Natural().Tenant with { Ruts = ["8001972684", " "] }).ToTenantEntity(Now);

        Assert.Equal(["8001972684"], tenant.Ruts.Select(r => r.Rut));
    }

    [Fact]
    public void ToInitialAdminEntity_NewAccount_IsActiveAdminThatMustChangePassword()
    {
        var dto = CreateTenantCommands.Juridica().Tenant;
        var tenant = dto.ToTenantEntity(Now);

        var admin = (dto.Admin with { Email = " Carlos@Acme.CO " }).ToInitialAdminEntity(tenant, NewAccount, Now);

        Assert.Equal(tenant.Id, admin.TenantId);
        Assert.Equal("kc-123", admin.IdentityId);
        Assert.Equal("79111222", admin.DocumentNumber);
        Assert.Equal("Carlos Gómez", admin.FullName);
        Assert.Equal("carlos@acme.co", admin.Email);
        Assert.Equal(UserRole.Admin, admin.Role);
        Assert.True(admin.MustChangePassword);
        Assert.True(admin.IsActive);
        Assert.Equal(Now, admin.CreatedAt);
    }

    [Fact]
    public void ToInitialAdminEntity_ForNaturalWithoutIdentification_TakesItFromTenant()
    {
        var dto = CreateTenantCommands.Natural().Tenant;

        var admin = dto.Admin.ToInitialAdminEntity(dto.ToTenantEntity(Now), NewAccount, Now);

        Assert.Equal("1020304050", admin.DocumentNumber);
        Assert.Equal("Ana Pérez", admin.FullName);
    }

    [Fact]
    public void ToInitialAdminEntity_ExistingAccount_KeepsItsPasswordWithoutPendingChange()
    {
        var dto = CreateTenantCommands.Juridica().Tenant;

        var admin = dto.Admin.ToInitialAdminEntity(dto.ToTenantEntity(Now), new ProvisionedIdentity("kc-123", IsNew: false, WasDisabled: false), Now);

        Assert.Equal("kc-123", admin.IdentityId);
        Assert.False(admin.MustChangePassword);
    }

    [Theory]
    [InlineData(true, false)]
    [InlineData(false, true)]
    public void ToResult_TellsWhetherTheAdminAlreadyHadAnAccount(bool isNew, bool expectedExistingAccount)
    {
        var dto = CreateTenantCommands.Juridica().Tenant;
        var tenant = dto.ToTenantEntity(Now);
        var identity = new ProvisionedIdentity("kc-123", isNew, WasDisabled: false);
        var admin = dto.Admin.ToInitialAdminEntity(tenant, identity, Now);

        var result = CreateTenantMapper.ToResult(tenant, admin, identity);

        Assert.Equal(expectedExistingAccount, result.Results.AdminHasExistingAccount);
        Assert.Equal(admin.Id, result.Results.AdminUserId);
    }

    [Fact]
    public void ToNewIdentityUser_SendsNormalizedAdminWithTemporaryPasswordAndNoDocument()
    {
        var dto = CreateTenantCommands.Natural().Tenant;
        var tenant = dto.ToTenantEntity(Now);

        var identityUser = (dto.Admin with { Email = " Ana@Correo.CO " }).ToNewIdentityUser(tenant);

        Assert.Equal("ana@correo.co", identityUser.Email);
        Assert.Equal("Ana Pérez", identityUser.FullName);
        Assert.Equal("Temporal123*", identityUser.TemporaryPassword);
        Assert.Equal(UserRole.Admin, identityUser.Role);
    }
}
