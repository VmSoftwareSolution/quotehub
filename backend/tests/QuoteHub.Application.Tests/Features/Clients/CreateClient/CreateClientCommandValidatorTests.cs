using QuoteHub.Application.Features.Clients.CreateClient.Commands;
using QuoteHub.Application.Features.Clients.CreateClient.Validators;
using QuoteHub.Application.Validation;
using QuoteHub.Domain.Enums;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Tests.Features.Clients.CreateClient;

public class CreateClientCommandValidatorTests
{
    private readonly CreateClientCommandValidator _validator;

    public CreateClientCommandValidatorTests()
    {
        ValidationConventions.Apply();
        _validator = new CreateClientCommandValidator();
    }

    [Fact]
    public void Validate_NitWithItsVerificationDigit_IsValid()
    {
        Assert.Equal(ClientEntities.NitVerificationDigit, NitVerificationDigit.Calculate(ClientEntities.Nit));
        Assert.True(_validator.Validate(CreateClientCommands.Nit()).IsValid);
    }

    [Fact]
    public void Validate_CcWithoutVerificationDigitNorContact_IsValid()
    {
        Assert.True(_validator.Validate(CreateClientCommands.Cc()).IsValid);
    }

    [Fact]
    public void Validate_NitWithoutVerificationDigit_FailsOnVerificationDigit()
    {
        AssertSingleError(
            CreateClientCommands.With(c => c with { VerificationDigit = null }), "verification_digit", Message.ClientVerificationDigitRequired);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(7)]
    [InlineData(9)]
    public void Validate_NitWithAnotherVerificationDigit_FailsOnVerificationDigit(int verificationDigit)
    {
        AssertSingleError(
            CreateClientCommands.With(c => c with { VerificationDigit = verificationDigit }),
            "verification_digit",
            Message.ClientVerificationDigitInvalid);
    }

    [Fact]
    public void Validate_CcWithVerificationDigit_FailsOnVerificationDigit()
    {
        AssertSingleError(
            CreateClientCommands.CcWith(c => c with { VerificationDigit = 3 }), "verification_digit", Message.ClientVerificationDigitNotAllowed);
    }

    [Theory]
    [InlineData("90012345")]
    [InlineData("9001234568")]
    public void Validate_NitWithoutNineDigits_FailsOnDocumentNumber(string documentNumber)
    {
        AssertSingleError(
            CreateClientCommands.With(c => c with { DocumentNumber = documentNumber }), "document_number", Message.ClientNitLengthInvalid);
    }

    [Theory]
    [InlineData("123456")]
    [InlineData("1234567890")]
    public void Validate_CcBetweenSixAndTenDigits_IsValid(string documentNumber)
    {
        Assert.True(_validator.Validate(CreateClientCommands.CcWith(c => c with { DocumentNumber = documentNumber })).IsValid);
    }

    [Theory]
    [InlineData("12345")]
    [InlineData("12345678901")]
    public void Validate_CcOutOfLength_FailsOnDocumentNumber(string documentNumber)
    {
        AssertSingleError(CreateClientCommands.CcWith(c => c with { DocumentNumber = documentNumber }), "document_number", Message.CcLengthInvalid);
    }

    [Theory]
    [InlineData("79.111.222")]
    [InlineData("79111222-1")]
    [InlineData(" 79111222")]
    [InlineData("79111222A")]
    public void Validate_DocumentWithNonDigits_FailsOnDocumentNumber(string documentNumber)
    {
        AssertSingleError(
            CreateClientCommands.CcWith(c => c with { DocumentNumber = documentNumber }), "document_number", Message.ClientDocumentNumberInvalid);
    }

    [Fact]
    public void Validate_MissingDocumentNumber_FailsOnDocumentNumber()
    {
        AssertSingleError(CreateClientCommands.CcWith(c => c with { DocumentNumber = "" }), "document_number", Message.ClientDocumentNumberRequired);
    }

    [Fact]
    public void Validate_UnknownDocumentType_FailsOnDocumentType()
    {
        var error = Assert.Single(_validator.Validate(CreateClientCommands.CcWith(c => c with { DocumentType = (DocumentType)99 })).Errors);

        Assert.Equal("document_type", error.PropertyName);
    }

    [Fact]
    public void Validate_MissingName_FailsOnName()
    {
        AssertSingleError(CreateClientCommands.With(c => c with { Name = " " }), "name", Message.ClientNameRequired);
    }

    [Fact]
    public void Validate_MissingAddress_FailsOnAddress()
    {
        AssertSingleError(CreateClientCommands.With(c => c with { Address = "" }), "address", Message.ClientAddressRequired);
    }

    [Fact]
    public void Validate_MissingCity_FailsOnCity()
    {
        AssertSingleError(CreateClientCommands.With(c => c with { City = "  " }), "city", Message.ClientCityRequired);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("tesoreria@acme.co")]
    public void Validate_ContactEmailEmptyOrWellFormed_IsValid(string? contactEmail)
    {
        Assert.True(_validator.Validate(CreateClientCommands.With(c => c with { ContactEmail = contactEmail })).IsValid);
    }

    [Theory]
    [InlineData("tesoreria")]
    [InlineData("tesoreria@")]
    [InlineData("teso@reria@acme.co")]
    [InlineData("teso reria@acme.co")]
    public void Validate_MalformedContactEmail_FailsOnContactEmail(string contactEmail)
    {
        var error = Assert.Single(_validator.Validate(CreateClientCommands.With(c => c with { ContactEmail = contactEmail })).Errors);

        Assert.Equal("contact_email", error.PropertyName);
    }

    [Fact]
    public void Validate_NameTooLong_FailsOnName()
    {
        var error = Assert.Single(
            _validator.Validate(CreateClientCommands.With(c => c with { Name = new string('a', ClientRules.MaxNameLength + 1) })).Errors);

        Assert.Equal("name", error.PropertyName);
    }

    private void AssertSingleError(CreateClientCommand command, string field, string message)
    {
        var error = Assert.Single(_validator.Validate(command).Errors);
        Assert.Equal(field, error.PropertyName);
        Assert.Equal(message, error.ErrorMessage);
    }
}
