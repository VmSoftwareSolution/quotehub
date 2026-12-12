using QuoteHub.Application.Features.Tenants.UpdateTenant.Mappers;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Tests.Features.Tenants.UpdateTenant;

public class UpdateTenantMapperTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 12, 15, 0, 0, TimeSpan.Zero);

    [Fact]
    public void ApplyTo_OverwritesEditableFieldsNormalized()
    {
        var tenant = TenantEntities.Acme();
        var command = UpdateTenantCommands.Juridica(tenant.Id);

        (command.Tenant with { DisplayName = "  Acme Colombia ", LegalName = " Acme Colombia S.A.S. ", IsActive = false }).ApplyTo(tenant, Now);

        Assert.Equal("Acme Colombia", tenant.DisplayName);
        Assert.Equal("Acme Colombia S.A.S.", tenant.LegalName);
        Assert.True(tenant.RequireApprovalForPdf);
        Assert.False(tenant.IsActive);
    }

    [Fact]
    public void ApplyTo_NeverChangesIdentity()
    {
        var tenant = TenantEntities.Acme();

        UpdateTenantCommands.Juridica(tenant.Id).Tenant.ApplyTo(tenant, Now);

        Assert.Equal("800197268", tenant.DocumentNumber);
        Assert.Equal(4, tenant.VerificationDigit);
        Assert.Equal(TenantEntities.CreatedAt, tenant.CreatedAt);
    }

    [Fact]
    public void ApplyTo_BlankLegalName_StoresNull()
    {
        var tenant = TenantEntities.Acme();
        var command = UpdateTenantCommands.Natural(tenant.Id);

        (command.Tenant with { LegalName = "  " }).ApplyTo(tenant, Now);

        Assert.Null(tenant.LegalName);
    }

    [Fact]
    public void ApplyTo_KeepsMatchingRutsRemovesMissingAndAddsNewOnes()
    {
        var tenant = TenantEntities.Acme("8001972684", "860002964");
        var kept = tenant.Ruts[0];
        var command = UpdateTenantCommands.Juridica(tenant.Id);

        (command.Tenant with { Ruts = [" 8001972684 ", "8909039388", " "] }).ApplyTo(tenant, Now);

        Assert.Equal(["8001972684", "8909039388"], tenant.Ruts.Select(r => r.Rut));
        Assert.Same(kept, tenant.Ruts[0]);
        var added = tenant.Ruts[1];
        Assert.Equal(tenant.Id, added.TenantId);
        Assert.Equal(Now, added.CreatedAt);
        Assert.NotEqual(Guid.Empty, added.Id);
    }

    [Fact]
    public void ApplyTo_NullRuts_RemovesAll()
    {
        var tenant = TenantEntities.Acme("8001972684");

        UpdateTenantCommands.Natural(tenant.Id).Tenant.ApplyTo(tenant, Now);

        Assert.Empty(tenant.Ruts);
    }

    [Theory]
    [InlineData(true, true, false)]
    [InlineData(true, false, true)]
    [InlineData(false, true, true)]
    public void ChangesActivation_ComparesRequestedWithCurrentStatus(bool current, bool requested, bool expected)
    {
        var tenant = TenantEntities.Acme();
        tenant.IsActive = current;
        var command = UpdateTenantCommands.Juridica(tenant.Id);

        Assert.Equal(expected, (command.Tenant with { IsActive = requested }).ChangesActivation(tenant));
    }

    [Fact]
    public void ToResult_ReturnsTenantIdWithMessage()
    {
        var tenant = TenantEntities.Acme();

        var result = UpdateTenantMapper.ToResult(tenant);

        Assert.Equal(Message.TenantUpdated, result.Message);
        Assert.Equal(tenant.Id, result.Results.TenantId);
    }
}
