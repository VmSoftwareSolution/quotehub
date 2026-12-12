using QuoteHub.Application.Features.Quotes.UpdateQuote.Commands;
using QuoteHub.Application.Features.Quotes.UpdateQuote.Dtos;
using QuoteHub.Application.Features.Quotes.UpdateQuote.Validators;
using QuoteHub.Application.Validation;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Tests.Features.Quotes.UpdateQuote;

public class UpdateQuoteCommandValidatorTests
{
    private readonly UpdateQuoteCommandValidator _validator;

    public UpdateQuoteCommandValidatorTests()
    {
        ValidationConventions.Apply();
        _validator = new UpdateQuoteCommandValidator();
    }

    private static UpdateQuoteCommand Command(int version, decimal amount = 100m) => new(QuoteEntities.TenantId, Guid.NewGuid(), QuoteEntities.IdentityId, new UpdateQuoteRequestDto
    {
        ClientId = Guid.NewGuid(),
        QuoteReasonId = Guid.NewGuid(),
        IssueCity = "Cali",
        IssueDate = new DateOnly(2026, 12, 1),
        Amount = amount,
        Description = "Concepto",
        Version = version,
    });

    [Fact]
    public void Validate_CompleteData_IsValid()
    {
        Assert.True(_validator.Validate(Command(version: 3)).IsValid);
    }

    [Fact]
    public void Validate_MissingVersion_ReportsVersion()
    {
        var error = Assert.Single(_validator.Validate(Command(version: 0)).Errors);

        Assert.Equal("version", error.PropertyName);
        Assert.Equal(Message.QuoteVersionRequired, error.ErrorMessage);
    }

    [Fact]
    public void Validate_InvalidAmount_ReportsAmount()
    {
        Assert.Equal("amount", Assert.Single(_validator.Validate(Command(version: 1, amount: 0)).Errors).PropertyName);
    }
}
