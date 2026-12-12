using QuoteHub.Application.Features.Clients.UpdateClient.Validators;
using QuoteHub.Application.Validation;
using QuoteHub.Domain.Enums;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Tests.Features.Clients.UpdateClient;

public class UpdateClientCommandValidatorTests
{
    private readonly UpdateClientCommandValidator _validator;

    public UpdateClientCommandValidatorTests()
    {
        ValidationConventions.Apply();
        _validator = new UpdateClientCommandValidator();
    }

    [Fact]
    public void Validate_CcWithoutVerificationDigit_IsValid()
    {
        Assert.True(_validator.Validate(UpdateClientCommands.With(c => c)).IsValid);
    }

    [Fact]
    public void Validate_NitWithItsVerificationDigit_IsValid()
    {
        var command = UpdateClientCommands.With(c => c with
        {
            DocumentType = DocumentType.NIT,
            DocumentNumber = ClientEntities.Nit,
            VerificationDigit = ClientEntities.NitVerificationDigit,
        });

        Assert.True(_validator.Validate(command).IsValid);
    }

    [Fact]
    public void Validate_NitWithAnotherVerificationDigit_FailsOnVerificationDigit()
    {
        var command = UpdateClientCommands.With(c => c with { DocumentType = DocumentType.NIT, DocumentNumber = ClientEntities.Nit, VerificationDigit = 1 });

        var error = Assert.Single(_validator.Validate(command).Errors);

        Assert.Equal("verification_digit", error.PropertyName);
        Assert.Equal(Message.ClientVerificationDigitInvalid, error.ErrorMessage);
    }

    [Fact]
    public void Validate_NitWithoutVerificationDigit_FailsOnVerificationDigit()
    {
        var command = UpdateClientCommands.With(c => c with { DocumentType = DocumentType.NIT, DocumentNumber = ClientEntities.Nit });

        var error = Assert.Single(_validator.Validate(command).Errors);

        Assert.Equal("verification_digit", error.PropertyName);
        Assert.Equal(Message.ClientVerificationDigitRequired, error.ErrorMessage);
    }

    [Fact]
    public void Validate_CcWithVerificationDigit_FailsOnVerificationDigit()
    {
        var error = Assert.Single(_validator.Validate(UpdateClientCommands.With(c => c with { VerificationDigit = 5 })).Errors);

        Assert.Equal("verification_digit", error.PropertyName);
        Assert.Equal(Message.ClientVerificationDigitNotAllowed, error.ErrorMessage);
    }

    [Fact]
    public void Validate_NitWithTenDigits_FailsOnDocumentNumber()
    {
        var command = UpdateClientCommands.With(c => c with { DocumentType = DocumentType.NIT, DocumentNumber = "9001234568", VerificationDigit = 8 });

        var error = Assert.Single(_validator.Validate(command).Errors);

        Assert.Equal("document_number", error.PropertyName);
        Assert.Equal(Message.ClientNitLengthInvalid, error.ErrorMessage);
    }

    [Fact]
    public void Validate_MissingName_FailsOnName()
    {
        var error = Assert.Single(_validator.Validate(UpdateClientCommands.With(c => c with { Name = "" })).Errors);

        Assert.Equal("name", error.PropertyName);
        Assert.Equal(Message.ClientNameRequired, error.ErrorMessage);
    }

    [Fact]
    public void Validate_MalformedContactEmail_FailsOnContactEmail()
    {
        Assert.Equal("contact_email", Assert.Single(_validator.Validate(UpdateClientCommands.With(c => c with { ContactEmail = "pagos" })).Errors).PropertyName);
    }
}
