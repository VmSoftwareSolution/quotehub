using QuoteHub.Application.Features.QuoteReasons.UpdateQuoteReason.Commands;
using QuoteHub.Application.Features.QuoteReasons.UpdateQuoteReason.Dtos;
using QuoteHub.Application.Features.QuoteReasons.UpdateQuoteReason.Validators;
using QuoteHub.Application.Validation;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Tests.Features.QuoteReasons.UpdateQuoteReason;

public class UpdateQuoteReasonCommandValidatorTests
{
    private readonly UpdateQuoteReasonCommandValidator _validator;

    public UpdateQuoteReasonCommandValidatorTests()
    {
        ValidationConventions.Apply();
        _validator = new UpdateQuoteReasonCommandValidator();
    }

    private static UpdateQuoteReasonCommand Command(string name = "Repuestos", string abbreviation = "RE", string description = "Venta de repuestos.") =>
        new(QuoteReasonEntities.TenantId, Guid.CreateVersion7(), new UpdateQuoteReasonRequestDto
        {
            Name = name,
            Abbreviation = abbreviation,
            Description = description,
            IsActive = true,
        });

    [Fact]
    public void Validate_CompleteData_IsValid()
    {
        Assert.True(_validator.Validate(Command()).IsValid);
    }

    [Theory]
    [InlineData("R")]
    [InlineData("RES")]
    [InlineData("12")]
    public void Validate_AbbreviationNotTwoLetters_FailsOnAbbreviation(string abbreviation)
    {
        var error = Assert.Single(_validator.Validate(Command(abbreviation: abbreviation)).Errors);

        Assert.Equal("abbreviation", error.PropertyName);
        Assert.Equal(Message.QuoteReasonAbbreviationInvalid, error.ErrorMessage);
    }

    [Fact]
    public void Validate_MissingName_FailsOnName()
    {
        Assert.Equal("name", Assert.Single(_validator.Validate(Command(name: "")).Errors).PropertyName);
    }

    [Fact]
    public void Validate_MissingDescription_FailsOnDescription()
    {
        var error = Assert.Single(_validator.Validate(Command(description: "")).Errors);

        Assert.Equal("description", error.PropertyName);
        Assert.Equal(Message.QuoteReasonDescriptionRequired, error.ErrorMessage);
    }
}
