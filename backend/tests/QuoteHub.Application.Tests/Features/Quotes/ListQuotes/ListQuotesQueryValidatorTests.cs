using QuoteHub.Application.Features.Quotes.ListQuotes.Dtos;
using QuoteHub.Application.Features.Quotes.ListQuotes.Queries;
using QuoteHub.Application.Features.Quotes.ListQuotes.Validators;
using QuoteHub.Application.Validation;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Tests.Features.Quotes.ListQuotes;

public class ListQuotesQueryValidatorTests
{
    private readonly ListQuotesQueryValidator _validator;

    public ListQuotesQueryValidatorTests()
    {
        ValidationConventions.Apply();
        _validator = new ListQuotesQueryValidator();
    }

    private static ListQuotesQuery Query(ListQuotesRequestDto filter) => new(QuoteEntities.TenantId, filter);

    [Fact]
    public async Task Validate_ValidRanges_IsValid()
    {
        var result = await _validator.ValidateAsync(Query(new ListQuotesRequestDto
        {
            IssuedFrom = new DateOnly(2026, 12, 1),
            IssuedTo = new DateOnly(2026, 12, 1),
            AmountMin = 0,
            AmountMax = 0,
            Status = "approved",
        }));

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task Validate_IssuedToBeforeIssuedFrom_IsRejected()
    {
        var result = await _validator.ValidateAsync(Query(new ListQuotesRequestDto
        {
            IssuedFrom = new DateOnly(2026, 12, 10),
            IssuedTo = new DateOnly(2026, 12, 1),
        }));

        var error = Assert.Single(result.Errors);
        Assert.Equal("issued_to", error.PropertyName);
        Assert.Equal(Message.QuoteIssuedRangeInvalid, error.ErrorMessage);
    }

    [Fact]
    public async Task Validate_AmountMaxBelowAmountMin_IsRejected()
    {
        var result = await _validator.ValidateAsync(Query(new ListQuotesRequestDto { AmountMin = 500, AmountMax = 100 }));

        var error = Assert.Single(result.Errors);
        Assert.Equal("amount_max", error.PropertyName);
        Assert.Equal(Message.QuoteAmountRangeInvalid, error.ErrorMessage);
    }

    [Fact]
    public async Task Validate_NegativeAmount_IsRejected()
    {
        var result = await _validator.ValidateAsync(Query(new ListQuotesRequestDto { AmountMin = -1 }));

        Assert.Equal(Message.QuoteAmountFilterInvalid, Assert.Single(result.Errors).ErrorMessage);
    }
}
