using QuoteHub.Application.Features.Users.UpdateUser.Commands;
using QuoteHub.Application.Features.Users.UpdateUser.Dtos;
using QuoteHub.Application.Features.Users.UpdateUser.Validators;
using QuoteHub.Application.Validation;
using QuoteHub.Domain.Enums;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Tests.Features.Users.UpdateUser;

public class UpdateUserCommandValidatorTests
{
    private readonly UpdateUserCommandValidator _validator;

    public UpdateUserCommandValidatorTests()
    {
        ValidationConventions.Apply();
        _validator = new UpdateUserCommandValidator();
    }

    private static UpdateUserCommand Command(string documentNumber = "1020304050", string fullName = "Laura Díaz", UserRole role = UserRole.Vendedor) =>
        new(TenantUserEntities.TenantId, Guid.CreateVersion7(), "kc-admin", new UpdateUserRequestDto
        {
            DocumentNumber = documentNumber,
            FullName = fullName,
            Role = role,
            IsActive = true,
        });

    [Fact]
    public void Validate_CompleteData_IsValid()
    {
        Assert.True(_validator.Validate(Command()).IsValid);
    }

    [Fact]
    public void Validate_DocumentNumberTooShort_FailsOnDocumentNumber()
    {
        var error = Assert.Single(_validator.Validate(Command(documentNumber: "123")).Errors);

        Assert.Equal("document_number", error.PropertyName);
        Assert.Equal(Message.CcLengthInvalid, error.ErrorMessage);
    }

    [Fact]
    public void Validate_FullNameTooLong_FailsOnFullName()
    {
        var error = Assert.Single(_validator.Validate(Command(fullName: new string('a', 151))).Errors);

        Assert.Equal("full_name", error.PropertyName);
    }

    [Fact]
    public void Validate_UnknownRole_FailsOnRole()
    {
        Assert.Equal("role", Assert.Single(_validator.Validate(Command(role: (UserRole)7)).Errors).PropertyName);
    }
}
