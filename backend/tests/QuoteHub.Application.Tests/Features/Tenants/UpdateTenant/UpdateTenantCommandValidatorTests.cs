using NSubstitute;
using QuoteHub.Application.Features.Tenants.UpdateTenant.Commands;
using QuoteHub.Application.Features.Tenants.UpdateTenant.Validators;
using QuoteHub.Application.Interfaces;
using QuoteHub.Application.Validation;
using QuoteHub.Domain.Enums;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Tests.Features.Tenants.UpdateTenant;

public class UpdateTenantCommandValidatorTests
{
    private static readonly Guid JuridicaId = Guid.CreateVersion7();
    private static readonly Guid NaturalId = Guid.CreateVersion7();

    private readonly ITenantRepository _tenantRepository = Substitute.For<ITenantRepository>();
    private readonly UpdateTenantCommandValidator _validator;

    public UpdateTenantCommandValidatorTests()
    {
        ValidationConventions.Apply();
        _tenantRepository.FindPersonTypeAsync(JuridicaId, Arg.Any<CancellationToken>()).Returns(PersonType.Juridica);
        _tenantRepository.FindPersonTypeAsync(NaturalId, Arg.Any<CancellationToken>()).Returns(PersonType.Natural);
        _validator = new UpdateTenantCommandValidator(_tenantRepository);
    }

    [Fact]
    public async Task Validate_ValidJuridica_Passes()
    {
        Assert.True((await _validator.ValidateAsync(UpdateTenantCommands.Juridica(JuridicaId))).IsValid);
    }

    [Fact]
    public async Task Validate_ValidNaturalWithoutLegalNameOrRuts_Passes()
    {
        Assert.True((await _validator.ValidateAsync(UpdateTenantCommands.Natural(NaturalId))).IsValid);
    }

    [Fact]
    public async Task Validate_UnknownTenant_LeavesTheNotFoundToTheHandler()
    {
        var command = UpdateTenantCommands.Juridica(Guid.CreateVersion7());

        Assert.True((await _validator.ValidateAsync(command with { Tenant = command.Tenant with { LegalName = null } })).IsValid);
    }

    public static TheoryData<UpdateTenantCommand, string> InvalidCommands()
    {
        var valid = UpdateTenantCommands.Juridica(JuridicaId);
        var tenant = valid.Tenant;
        return new TheoryData<UpdateTenantCommand, string>
        {
            { valid with { Tenant = tenant with { DisplayName = " " } }, "display_name" },
            { valid with { Tenant = tenant with { DisplayName = new string('a', 151) } }, "display_name" },
            { valid with { Tenant = tenant with { LegalName = new string('a', 201) } }, "legal_name" },
            { valid with { Tenant = tenant with { Ruts = ["8001972684", new string('9', 21)] } }, "ruts[1]" },
        };
    }

    [Theory]
    [MemberData(nameof(InvalidCommands))]
    public async Task Validate_InvalidField_FailsOnThatSnakeCaseField(UpdateTenantCommand command, string property)
    {
        var result = await _validator.ValidateAsync(command);

        Assert.Contains(result.Errors, e => e.PropertyName == property);
    }

    public static TheoryData<UpdateTenantCommand, string, string> BrokenBusinessRules()
    {
        var juridica = UpdateTenantCommands.Juridica(JuridicaId);
        var natural = UpdateTenantCommands.Natural(NaturalId);
        return new TheoryData<UpdateTenantCommand, string, string>
        {
            { juridica with { Tenant = juridica.Tenant with { LegalName = " " } }, "legal_name", Message.TenantLegalNameRequired },
            { natural with { Tenant = natural.Tenant with { LegalName = "Ana S.A.S." } }, "legal_name", Message.TenantLegalNameNotAllowed },
            { natural with { Tenant = natural.Tenant with { Ruts = [" "] } }, "ruts[0]", Message.TenantRutRequired },
            { natural with { Tenant = natural.Tenant with { Ruts = ["80019726"] } }, "ruts[0]", Message.TenantRutInvalid },
            { natural with { Tenant = natural.Tenant with { Ruts = ["RUT-1"] } }, "ruts[0]", Message.TenantRutInvalid },
            { natural with { Tenant = natural.Tenant with { Ruts = ["8001972684", " 8001972684 "] } }, "ruts", Message.TenantRutsDuplicated },
            { natural with { Tenant = natural.Tenant with { Ruts = [.. Enumerable.Range(1, 11).Select(i => $"90012345{i:D2}")] } }, "ruts", Message.TenantRutsTooMany },
        };
    }

    [Theory]
    [MemberData(nameof(BrokenBusinessRules))]
    public async Task Validate_BrokenBusinessRule_FailsOnThatFieldWithItsMessage(UpdateTenantCommand command, string property, string message)
    {
        var result = await _validator.ValidateAsync(command);

        Assert.Contains(result.Errors, e => e.PropertyName == property && e.ErrorMessage == message);
    }
}
