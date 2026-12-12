using QuoteHub.Application.Features.Users.CreateUser.Commands;
using QuoteHub.Application.Features.Users.CreateUser.Validators;
using QuoteHub.Application.Validation;
using QuoteHub.Domain.Enums;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Tests.Features.Users.CreateUser;

public class CreateUserCommandValidatorTests
{
    private readonly CreateUserCommandValidator _validator;

    public CreateUserCommandValidatorTests()
    {
        ValidationConventions.Apply();
        _validator = new CreateUserCommandValidator();
    }

    [Theory]
    [InlineData(UserRole.Admin)]
    [InlineData(UserRole.Supervisor)]
    [InlineData(UserRole.Vendedor)]
    public void Validate_AnyTenantRole_IsValid(UserRole role)
    {
        Assert.True(_validator.Validate(CreateUserCommands.With(u => u with { Role = role })).IsValid);
    }

    [Fact]
    public void Validate_UnknownRole_FailsOnRole()
    {
        AssertSingleError(CreateUserCommands.With(u => u with { Role = (UserRole)99 }), "role");
    }

    [Fact]
    public void Validate_MissingDocumentNumber_FailsOnDocumentNumber()
    {
        AssertSingleError(CreateUserCommands.With(u => u with { DocumentNumber = "" }), "document_number", Message.UserDocumentNumberRequired);
    }

    [Theory]
    [InlineData("12345")]
    [InlineData("12345678901")]
    public void Validate_DocumentNumberOutOfCcRange_FailsOnDocumentNumber(string documentNumber)
    {
        AssertSingleError(CreateUserCommands.With(u => u with { DocumentNumber = documentNumber }), "document_number", Message.CcLengthInvalid);
    }

    [Fact]
    public void Validate_DocumentNumberWithLetters_FailsOnDocumentNumber()
    {
        AssertSingleError(CreateUserCommands.With(u => u with { DocumentNumber = "10203A4050" }), "document_number");
    }

    [Fact]
    public void Validate_MissingFullName_FailsOnFullName()
    {
        AssertSingleError(CreateUserCommands.With(u => u with { FullName = " " }), "full_name", Message.UserFullNameRequired);
    }

    [Fact]
    public void Validate_InvalidEmail_FailsOnEmail()
    {
        AssertSingleError(CreateUserCommands.With(u => u with { Email = "laura" }), "email");
    }

    [Fact]
    public void Validate_ShortPassword_FailsOnTemporaryPassword()
    {
        AssertSingleError(CreateUserCommands.With(u => u with { TemporaryPassword = "1234567" }), "temporary_password");
    }

    [Fact]
    public void Validate_PasswordEqualsEmail_FailsOnTemporaryPassword()
    {
        AssertSingleError(
            CreateUserCommands.With(u => u with { Email = "laura@acme.co", TemporaryPassword = "LAURA@acme.co" }),
            "temporary_password",
            Message.UserTemporaryPasswordEqualsEmail);
    }

    private void AssertSingleError(CreateUserCommand command, string field, string? message = null)
    {
        var error = Assert.Single(_validator.Validate(command).Errors);
        Assert.Equal(field, error.PropertyName);
        if (message is not null)
        {
            Assert.Equal(message, error.ErrorMessage);
        }
    }
}
