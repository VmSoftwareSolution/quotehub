using QuoteHub.Application.Features.BillingProfiles.UpdateBillingProfile.Commands;
using QuoteHub.Application.Features.BillingProfiles.UpdateBillingProfile.Validators;
using QuoteHub.Application.Validation;
using QuoteHub.Domain.Enums;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Tests.Features.BillingProfiles.UpdateBillingProfile;

public class UpdateBillingProfileCommandValidatorTests
{
    private readonly UpdateBillingProfileCommandValidator _validator;

    public UpdateBillingProfileCommandValidatorTests()
    {
        ValidationConventions.Apply();
        _validator = new UpdateBillingProfileCommandValidator();
    }

    public static TheoryData<string, string> RequiredFields() => new()
    {
        { "economic_activities", Message.BillingProfileEconomicActivitiesRequired },
        { "tax_regime", Message.BillingProfileTaxRegimeRequired },
        { "address", Message.BillingProfileAddressRequired },
        { "city", Message.BillingProfileCityRequired },
        { "phone", Message.BillingProfilePhoneRequired },
        { "email", Message.BillingProfileEmailRequired },
        { "bank_name", Message.BillingProfileBankNameRequired },
        { "declarations", Message.BillingProfileDeclarationsRequired },
    };

    private static UpdateBillingProfileCommand WithBlank(string field) => UpdateBillingProfileCommands.With(p => field switch
    {
        "economic_activities" => p with { EconomicActivities = " " },
        "tax_regime" => p with { TaxRegime = "" },
        "address" => p with { Address = " " },
        "city" => p with { City = "" },
        "phone" => p with { Phone = " " },
        "email" => p with { Email = "" },
        "bank_name" => p with { BankName = " " },
        "declarations" => p with { Declarations = "" },
        _ => throw new ArgumentOutOfRangeException(nameof(field), field, null),
    });

    [Fact]
    public void Validate_CompleteData_IsValid()
    {
        Assert.True(_validator.Validate(UpdateBillingProfileCommands.Complete()).IsValid);
    }

    [Fact]
    public void Validate_WithoutDocumentIssuePlace_IsValid()
    {
        Assert.True(_validator.Validate(UpdateBillingProfileCommands.With(p => p with { DocumentIssuePlace = null })).IsValid);
    }

    [Theory]
    [MemberData(nameof(RequiredFields))]
    public void Validate_MissingRequiredField_FailsOnThatField(string field, string message)
    {
        var error = Assert.Single(_validator.Validate(WithBlank(field)).Errors);

        Assert.Equal(field, error.PropertyName);
        Assert.Equal(message, error.ErrorMessage);
    }

    [Theory]
    [InlineData("12345")]
    [InlineData("123-456789-01")]
    [InlineData("123456789012345678901234567890")]
    public void Validate_BankAccountWithDigitsAndInnerDashes_IsValid(string bankAccountNumber)
    {
        Assert.True(_validator.Validate(UpdateBillingProfileCommands.With(p => p with { BankAccountNumber = bankAccountNumber })).IsValid);
    }

    [Theory]
    [InlineData("")]
    [InlineData("1234")]
    [InlineData("-12345")]
    [InlineData("12345-")]
    [InlineData("12a45")]
    [InlineData("123 456")]
    [InlineData("1234567890123456789012345678901")]
    public void Validate_InvalidBankAccountNumber_FailsOnBankAccountNumber(string bankAccountNumber)
    {
        var error = Assert.Single(_validator.Validate(UpdateBillingProfileCommands.With(p => p with { BankAccountNumber = bankAccountNumber })).Errors);

        Assert.Equal("bank_account_number", error.PropertyName);
        Assert.Equal(Message.BillingProfileBankAccountNumberInvalid, error.ErrorMessage);
    }

    [Fact]
    public void Validate_UnknownBankAccountType_FailsOnBankAccountType()
    {
        var error = Assert.Single(
            _validator.Validate(UpdateBillingProfileCommands.With(p => p with { BankAccountType = (BankAccountType)9 })).Errors);

        Assert.Equal("bank_account_type", error.PropertyName);
    }

    [Theory]
    [InlineData("cobros")]
    [InlineData("cobros@")]
    public void Validate_MalformedEmail_FailsOnEmail(string email)
    {
        Assert.Equal("email", Assert.Single(_validator.Validate(UpdateBillingProfileCommands.With(p => p with { Email = email })).Errors).PropertyName);
    }

    [Fact]
    public void Validate_DeclarationsTooLong_FailsOnDeclarations()
    {
        var error = Assert.Single(_validator.Validate(UpdateBillingProfileCommands.With(p => p with { Declarations = new string('a', 4001) })).Errors);

        Assert.Equal("declarations", error.PropertyName);
    }
}
