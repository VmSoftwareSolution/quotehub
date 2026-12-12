using QuoteHub.Application.Features.QuoteReasons.ListQuoteReasons.Dtos;
using QuoteHub.Application.Features.QuoteReasons.ListQuoteReasons.Queries;
using QuoteHub.Application.Features.QuoteReasons.ListQuoteReasons.Validators;
using QuoteHub.Application.Validation;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Tests.Features.QuoteReasons.ListQuoteReasons;

public class ListQuoteReasonsQueryValidatorTests
{
    private readonly ListQuoteReasonsQueryValidator _validator;

    public ListQuoteReasonsQueryValidatorTests()
    {
        ValidationConventions.Apply();
        _validator = new ListQuoteReasonsQueryValidator();
    }

    private static ListQuoteReasonsQuery With(ListQuoteReasonsRequestDto filter) => new(QuoteReasonEntities.TenantId, filter);

    [Theory]
    [InlineData("name")]
    [InlineData("abbreviation")]
    [InlineData("status")]
    [InlineData("created_at")]
    public void Validate_KnownSortBy_IsValid(string sortBy)
    {
        Assert.True(_validator.Validate(With(new ListQuoteReasonsRequestDto { SortBy = sortBy, SortOrder = "asc", Search = "rep" })).IsValid);
    }

    [Theory]
    [InlineData("description")]
    [InlineData("Name1")]
    public void Validate_UnknownSortBy_FailsOnSortBy(string sortBy)
    {
        var error = Assert.Single(_validator.Validate(With(new ListQuoteReasonsRequestDto { SortBy = sortBy })).Errors);

        Assert.Equal("sort_by", error.PropertyName);
        Assert.Equal(Message.QuoteReasonSortByInvalid, error.ErrorMessage);
    }

    [Fact]
    public void Validate_PageSizeOutOfRange_FailsOnPageSize()
    {
        var error = Assert.Single(_validator.Validate(With(new ListQuoteReasonsRequestDto { PageSize = 101 })).Errors);

        Assert.Equal("page_size", error.PropertyName);
    }
}
