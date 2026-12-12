using QuoteHub.Application.Features.Tenants.CreateTenant.Commands;
using QuoteHub.Application.Features.Tenants.CreateTenant.Validators;
using QuoteHub.Application.Validation;
using QuoteHub.Domain.Enums;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Tests.Features.Tenants.CreateTenant;

public class CreateTenantCommandValidatorTests
{
    private readonly CreateTenantCommandValidator _validator;

    public CreateTenantCommandValidatorTests()
    {
        ValidationConventions.Apply();
        _validator = new CreateTenantCommandValidator();
    }

    [Fact]
    public void Validate_ValidJuridica_Passes()
    {
        Assert.True(_validator.Validate(CreateTenantCommands.Juridica()).IsValid);
    }

    [Fact]
    public void Validate_SeveralDistinctRuts_Passes()
    {
        var valid = CreateTenantCommands.Juridica();

        Assert.True(_validator.Validate(valid with { Tenant = valid.Tenant with { Ruts = ["8001972684", "900123456", "860002964"] } }).IsValid);
    }

    [Fact]
    public void Validate_ValidNaturalWithoutAdminIdentification_Passes()
    {
        Assert.True(_validator.Validate(CreateTenantCommands.Natural()).IsValid);
    }

    [Theory]
    [InlineData("123456")]
    [InlineData("1020304050")]
    public void Validate_NaturalWithCcWithinLength_Passes(string documentNumber)
    {
        var valid = CreateTenantCommands.Natural();

        Assert.True(_validator.Validate(valid with { Tenant = valid.Tenant with { DocumentNumber = documentNumber } }).IsValid);
    }

    public static TheoryData<CreateTenantCommand, string> InvalidCommands()
    {
        var valid = CreateTenantCommands.Juridica();
        var tenant = valid.Tenant;
        return new TheoryData<CreateTenantCommand, string>
        {
            { valid with { Tenant = tenant with { DisplayName = " " } }, "display_name" },
            { valid with { Tenant = tenant with { DocumentNumber = "" } }, "document_number" },
            { valid with { Tenant = tenant with { DocumentNumber = "800-197-268" } }, "document_number" },
            { valid with { Tenant = tenant with { VerificationDigit = 10 } }, "verification_digit" },
            { valid with { Tenant = tenant with { PersonType = (PersonType)99 } }, "person_type" },
            { valid with { Tenant = tenant with { DocumentType = (DocumentType)99 } }, "document_type" },
            { valid with { Tenant = tenant with { Admin = tenant.Admin with { Email = "not-an-email" } } }, "admin.email" },
            { valid with { Tenant = tenant with { Admin = tenant.Admin with { TemporaryPassword = "short" } } }, "admin.temporary_password" },
            { valid with { Tenant = tenant with { Admin = tenant.Admin with { DocumentNumber = "79.111.222" } } }, "admin.document_number" },
            { valid with { Tenant = tenant with { Admin = null! } }, "admin" },
            { valid with { Tenant = tenant with { Ruts = ["8001972684", new string('9', 21)] } }, "ruts[1]" },
        };
    }

    [Theory]
    [MemberData(nameof(InvalidCommands))]
    public void Validate_InvalidField_FailsOnThatSnakeCaseField(CreateTenantCommand command, string property)
    {
        var result = _validator.Validate(command);

        Assert.Contains(result.Errors, e => e.PropertyName == property);
    }

    public static TheoryData<CreateTenantCommand, string, string> BrokenBusinessRules()
    {
        var juridica = CreateTenantCommands.Juridica();
        var natural = CreateTenantCommands.Natural();
        return new TheoryData<CreateTenantCommand, string, string>
        {
            { juridica with { Tenant = juridica.Tenant with { DocumentType = DocumentType.CC } }, "document_type", Message.TenantJuridicaRequiresNit },
            { juridica with { Tenant = juridica.Tenant with { LegalName = " " } }, "legal_name", Message.TenantLegalNameRequired },
            { juridica with { Tenant = juridica.Tenant with { VerificationDigit = null } }, "verification_digit", Message.TenantVerificationDigitRequired },
            { juridica with { Tenant = juridica.Tenant with { VerificationDigit = 5 } }, "verification_digit", Message.TenantVerificationDigitInvalid },
            { juridica with { Tenant = juridica.Tenant with { Admin = juridica.Tenant.Admin with { DocumentNumber = null } } }, "admin.document_number", Message.UserAdminDocumentNumberRequired },
            { juridica with { Tenant = juridica.Tenant with { Admin = juridica.Tenant.Admin with { FullName = " " } } }, "admin.full_name", Message.UserAdminFullNameRequired },
            { juridica with { Tenant = juridica.Tenant with { Admin = juridica.Tenant.Admin with { TemporaryPassword = "Carlos@Acme.co" } } }, "admin.temporary_password", Message.UserTemporaryPasswordEqualsEmail },
            { natural with { Tenant = natural.Tenant with { DocumentType = DocumentType.NIT } }, "document_type", Message.TenantNaturalRequiresCc },
            { natural with { Tenant = natural.Tenant with { LegalName = "Ana S.A.S." } }, "legal_name", Message.TenantLegalNameNotAllowed },
            { natural with { Tenant = natural.Tenant with { VerificationDigit = 3 } }, "verification_digit", Message.TenantVerificationDigitNotAllowed },
            { natural with { Tenant = natural.Tenant with { Ruts = [" "] } }, "ruts[0]", Message.TenantRutRequired },
            { juridica with { Tenant = juridica.Tenant with { DocumentNumber = "80019726" } }, "document_number", Message.TenantNitLengthInvalid },
            { juridica with { Tenant = juridica.Tenant with { DocumentNumber = "8001972680" } }, "document_number", Message.TenantNitLengthInvalid },
            { natural with { Tenant = natural.Tenant with { DocumentNumber = "12345" } }, "document_number", Message.CcLengthInvalid },
            { natural with { Tenant = natural.Tenant with { DocumentNumber = "10203040506" } }, "document_number", Message.CcLengthInvalid },
            { juridica with { Tenant = juridica.Tenant with { Admin = juridica.Tenant.Admin with { DocumentNumber = "12345" } } }, "admin.document_number", Message.CcLengthInvalid },
            { natural with { Tenant = natural.Tenant with { Ruts = ["80019726"] } }, "ruts[0]", Message.TenantRutInvalid },
            { natural with { Tenant = natural.Tenant with { Ruts = ["80019726841"] } }, "ruts[0]", Message.TenantRutInvalid },
            { natural with { Tenant = natural.Tenant with { Ruts = ["800197268-4"] } }, "ruts[0]", Message.TenantRutInvalid },
            { natural with { Tenant = natural.Tenant with { Ruts = ["8001972684", " 8001972684 "] } }, "ruts", Message.TenantRutsDuplicated },
            { natural with { Tenant = natural.Tenant with { Ruts = [.. Enumerable.Range(1, 11).Select(i => $"90012345{i:D2}")] } }, "ruts", Message.TenantRutsTooMany },
        };
    }

    [Theory]
    [MemberData(nameof(BrokenBusinessRules))]
    public void Validate_BrokenBusinessRule_FailsOnThatFieldWithItsMessage(CreateTenantCommand command, string property, string message)
    {
        var result = _validator.Validate(command);

        Assert.Contains(result.Errors, e => e.PropertyName == property && e.ErrorMessage == message);
    }

    [Fact]
    public void Validate_JuridicaWithNonNumericNit_ReportsTheFormatWithoutCheckingDigit()
    {
        var valid = CreateTenantCommands.Juridica();

        var result = _validator.Validate(valid with { Tenant = valid.Tenant with { DocumentNumber = "80019726A" } });

        Assert.Contains(result.Errors, e => e.PropertyName == "document_number");
        Assert.DoesNotContain(result.Errors, e => e.ErrorMessage == Message.TenantVerificationDigitInvalid);
    }

    [Fact]
    public void Validate_NitWithWrongLength_ReportsOnlyTheLengthWithoutCheckingDigit()
    {
        var valid = CreateTenantCommands.Juridica();

        var result = _validator.Validate(valid with { Tenant = valid.Tenant with { DocumentNumber = "80019726" } });

        Assert.Contains(result.Errors, e => e.ErrorMessage == Message.TenantNitLengthInvalid);
        Assert.DoesNotContain(result.Errors, e => e.ErrorMessage == Message.TenantVerificationDigitInvalid);
    }

    [Fact]
    public void Validate_InvalidField_ExplainsInSpanishUsingTheJsonName()
    {
        var valid = CreateTenantCommands.Juridica();
        var result = _validator.Validate(valid with { Tenant = valid.Tenant with { DisplayName = "" } });

        Assert.Contains(result.Errors, e => e.ErrorMessage == "'display_name' no debería estar vacío.");
    }
}
