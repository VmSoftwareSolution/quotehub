using QuoteHub.Application.Features.Quotes.CreateQuote.Validators;
using QuoteHub.Application.Validation;
using QuoteHub.Domain.Enums;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Tests.Features.Quotes.CreateQuote;

public class CreateQuoteCommandValidatorTests
{
    private readonly CreateQuoteCommandValidator _validator;

    public CreateQuoteCommandValidatorTests()
    {
        ValidationConventions.Apply();
        _validator = new CreateQuoteCommandValidator();
    }

    [Fact]
    public void Validate_CompleteData_IsValid()
    {
        Assert.True(_validator.Validate(CreateQuoteCommands.Command()).IsValid);
    }

    [Fact]
    public void Validate_WithoutOptionalFields_IsValid()
    {
        var command = CreateQuoteCommands.With(r => r with { PeriodStart = null, PeriodEnd = null, ContractReference = null, WithholdingOption = null });

        Assert.True(_validator.Validate(command).IsValid);
    }

    [Theory]
    [InlineData("0")]
    [InlineData("-10")]
    [InlineData("10.555")]
    [InlineData("1000000000000")]
    public void Validate_InvalidAmount_ReportsAmount(string amount)
    {
        var command = CreateQuoteCommands.With(r => r with { Amount = decimal.Parse(amount, System.Globalization.CultureInfo.InvariantCulture) });

        var error = Assert.Single(_validator.Validate(command).Errors);

        Assert.Equal("amount", error.PropertyName);
        Assert.Equal(Message.QuoteAmountInvalid, error.ErrorMessage);
    }

    [Fact]
    public void Validate_PeriodWithOnlyStart_ReportsIncompletePeriod()
    {
        var command = CreateQuoteCommands.With(r => r with { PeriodEnd = null });

        var error = Assert.Single(_validator.Validate(command).Errors);

        Assert.Equal("period_end", error.PropertyName);
        Assert.Equal(Message.QuotePeriodIncomplete, error.ErrorMessage);
    }

    [Fact]
    public void Validate_PeriodEndBeforeStart_ReportsInvalidPeriod()
    {
        var command = CreateQuoteCommands.With(r => r with { PeriodStart = new DateOnly(2026, 11, 30), PeriodEnd = new DateOnly(2026, 11, 1) });

        var error = Assert.Single(_validator.Validate(command).Errors);

        Assert.Equal(Message.QuotePeriodInvalid, error.ErrorMessage);
    }

    [Fact]
    public void Validate_MissingTextsAndReferences_ReportsEachField()
    {
        var command = CreateQuoteCommands.With(r => r with
        {
            ClientId = Guid.Empty,
            QuoteReasonId = Guid.Empty,
            IssueCity = " ",
            IssueDate = default,
            Description = "",
        });

        var fields = _validator.Validate(command).Errors.Select(e => e.PropertyName).ToHashSet();

        Assert.Equal(["client_id", "description", "issue_city", "issue_date", "quote_reason_id"], fields.Order());
    }

    [Fact]
    public void Validate_UnknownWithholdingOption_ReportsIt()
    {
        var command = CreateQuoteCommands.With(r => r with { WithholdingOption = (WithholdingOption)9 });

        Assert.Equal("withholding_option", Assert.Single(_validator.Validate(command).Errors).PropertyName);
    }

    [Fact]
    public void Validate_TooLongDescription_ReportsIt()
    {
        var command = CreateQuoteCommands.With(r => r with { Description = new string('x', QuoteRules.MaxDescriptionLength + 1) });

        Assert.Equal("description", Assert.Single(_validator.Validate(command).Errors).PropertyName);
    }
}
