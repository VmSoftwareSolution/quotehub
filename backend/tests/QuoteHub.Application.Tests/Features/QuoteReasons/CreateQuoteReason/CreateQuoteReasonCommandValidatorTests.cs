using QuoteHub.Application.Features.QuoteReasons.CreateQuoteReason.Commands;
using QuoteHub.Application.Features.QuoteReasons.CreateQuoteReason.Validators;
using QuoteHub.Application.Validation;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Tests.Features.QuoteReasons.CreateQuoteReason;

public class CreateQuoteReasonCommandValidatorTests
{
    private readonly CreateQuoteReasonCommandValidator _validator;

    public CreateQuoteReasonCommandValidatorTests()
    {
        ValidationConventions.Apply();
        _validator = new CreateQuoteReasonCommandValidator();
    }

    [Fact]
    public void Validate_CompleteData_IsValid()
    {
        Assert.True(_validator.Validate(CreateQuoteReasonCommands.Soporte()).IsValid);
    }

    [Theory]
    [InlineData("RE")]
    [InlineData("so")]
    [InlineData(" Rp ")]
    public void Validate_TwoLetters_IsValid(string abbreviation)
    {
        Assert.True(_validator.Validate(CreateQuoteReasonCommands.With(r => r with { Abbreviation = abbreviation })).IsValid);
    }

    [Theory]
    [InlineData("R")]
    [InlineData("REP")]
    [InlineData("R1")]
    [InlineData("R-")]
    [InlineData("R E")]
    [InlineData("ÑA")]
    public void Validate_AbbreviationNotTwoLetters_FailsOnAbbreviation(string abbreviation)
    {
        AssertSingleError(
            CreateQuoteReasonCommands.With(r => r with { Abbreviation = abbreviation }), "abbreviation", Message.QuoteReasonAbbreviationInvalid);
    }

    [Fact]
    public void Validate_MissingAbbreviation_FailsOnAbbreviation()
    {
        AssertSingleError(
            CreateQuoteReasonCommands.With(r => r with { Abbreviation = "  " }), "abbreviation", Message.QuoteReasonAbbreviationRequired);
    }

    [Fact]
    public void Validate_MissingName_FailsOnName()
    {
        AssertSingleError(CreateQuoteReasonCommands.With(r => r with { Name = "" }), "name", Message.QuoteReasonNameRequired);
    }

    [Fact]
    public void Validate_NameTooLong_FailsOnName()
    {
        var error = Assert.Single(_validator.Validate(CreateQuoteReasonCommands.With(r => r with { Name = new string('a', 101) })).Errors);

        Assert.Equal("name", error.PropertyName);
    }

    [Fact]
    public void Validate_MissingDescription_FailsOnDescription()
    {
        AssertSingleError(
            CreateQuoteReasonCommands.With(r => r with { Description = " " }), "description", Message.QuoteReasonDescriptionRequired);
    }

    [Fact]
    public void Validate_DescriptionTooLong_FailsOnDescription()
    {
        var error = Assert.Single(
            _validator.Validate(CreateQuoteReasonCommands.With(r => r with { Description = new string('a', 501) })).Errors);

        Assert.Equal("description", error.PropertyName);
    }

    private void AssertSingleError(CreateQuoteReasonCommand command, string field, string message)
    {
        var error = Assert.Single(_validator.Validate(command).Errors);
        Assert.Equal(field, error.PropertyName);
        Assert.Equal(message, error.ErrorMessage);
    }
}
