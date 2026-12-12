using QuoteHub.Application.Features.Tenants.CreateTenant.Mappers;
using QuoteHub.Domain.Enums;

namespace QuoteHub.Application.Tests.Features.Tenants.CreateTenant;

public class CreateTenantMapperTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 12, 10, 0, 0, TimeSpan.Zero);

    [Fact]
    public void ToTenantEntity_CopiesFieldsAndCreatesActiveTenant()
    {
        var dto = CreateTenantCommands.Juridica().Tenant with { DisplayName = " Acme ", LegalName = " Acme S.A.S. ", Rut = "800197268-4" };

        var tenant = dto.ToTenantEntity(Now);

        Assert.NotEqual(Guid.Empty, tenant.Id);
        Assert.Equal(PersonType.Juridica, tenant.PersonType);
        Assert.Equal("Acme", tenant.DisplayName);
        Assert.Equal("Acme S.A.S.", tenant.LegalName);
        Assert.Equal(DocumentType.NIT, tenant.DocumentType);
        Assert.Equal("800197268", tenant.DocumentNumber);
        Assert.Equal(4, tenant.VerificationDigit);
        Assert.Equal("800197268-4", tenant.Rut);
        Assert.True(tenant.RequireApprovalForPdf);
        Assert.True(tenant.IsActive);
        Assert.Equal(Now, tenant.CreatedAt);
    }

    [Fact]
    public void ToTenantEntity_BlankOptionalFields_AreStoredAsNull()
    {
        var tenant = (CreateTenantCommands.Natural().Tenant with { LegalName = "  ", Rut = " " }).ToTenantEntity(Now);

        Assert.Null(tenant.LegalName);
        Assert.Null(tenant.Rut);
    }

    [Fact]
    public void ToInitialAdminEntity_IsActiveAdminThatMustChangePassword()
    {
        var dto = CreateTenantCommands.Juridica().Tenant;
        var tenant = dto.ToTenantEntity(Now);

        var admin = (dto.Admin with { Email = " Carlos@Acme.CO " }).ToInitialAdminEntity(tenant, "kc-123", Now);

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

        var admin = dto.Admin.ToInitialAdminEntity(dto.ToTenantEntity(Now), "kc-123", Now);

        Assert.Equal("1020304050", admin.DocumentNumber);
        Assert.Equal("Ana Pérez", admin.FullName);
    }

    [Fact]
    public void ToNewIdentityUser_SendsNormalizedAdminWithTemporaryPasswordAndNoDocument()
    {
        var dto = CreateTenantCommands.Natural().Tenant;
        var tenant = dto.ToTenantEntity(Now);

        var identityUser = (dto.Admin with { Email = " Ana@Correo.CO " }).ToNewIdentityUser(tenant);

        Assert.Equal(tenant.Id, identityUser.TenantId);
        Assert.Equal("ana@correo.co", identityUser.Email);
        Assert.Equal("Ana Pérez", identityUser.FullName);
        Assert.Equal("Temporal123*", identityUser.TemporaryPassword);
        Assert.Equal(UserRole.Admin, identityUser.Role);
    }
}
