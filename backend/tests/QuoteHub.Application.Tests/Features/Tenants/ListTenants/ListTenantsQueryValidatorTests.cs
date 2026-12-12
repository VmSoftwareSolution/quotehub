using QuoteHub.Application.Features.Tenants.ListTenants.Dtos;
using QuoteHub.Application.Features.Tenants.ListTenants.Queries;
using QuoteHub.Application.Features.Tenants.ListTenants.Validators;
using QuoteHub.Application.Validation;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Tests.Features.Tenants.ListTenants;

public class ListTenantsQueryValidatorTests
{
    private readonly ListTenantsQueryValidator _validator;

    public ListTenantsQueryValidatorTests()
    {
        ValidationConventions.Apply();
        _validator = new ListTenantsQueryValidator();
    }

    [Fact]
    public void Validate_WithoutFilters_IsValid()
    {
        Assert.True(_validator.Validate(ListTenantsQueries.Default()).IsValid);
    }

    [Fact]
    public void Validate_AllFiltersAndSort_IsValid()
    {
        var query = ListTenantsQueries.With(new ListTenantsRequestDto
        {
            Page = 2,
            PageSize = 100,
            Name = "acme",
            DocumentNumber = "800197268",
            IsActive = true,
            SortBy = "document_number",
            SortOrder = "DESC",
        });

        Assert.True(_validator.Validate(query).IsValid);
    }

    [Theory]
    [InlineData("name")]
    [InlineData("document_number")]
    [InlineData("status")]
    [InlineData("created_at")]
    public void Validate_KnownSortBy_IsValid(string sortBy)
    {
        Assert.True(_validator.Validate(ListTenantsQueries.With(new ListTenantsRequestDto { SortBy = sortBy })).IsValid);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Validate_PageBelowOne_FailsOnPage(int page)
    {
        AssertSingleError(ListTenantsQueries.Page(page, null), "page", Message.PageInvalid);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(101)]
    public void Validate_PageSizeOutOfRange_FailsOnPageSize(int pageSize)
    {
        AssertSingleError(ListTenantsQueries.Page(null, pageSize), "page_size", Message.PageSizeInvalid);
    }

    [Theory]
    [InlineData("legal_name")]
    [InlineData("1")]
    [InlineData("DocumentNumber")]
    public void Validate_UnknownSortBy_FailsOnSortBy(string sortBy)
    {
        AssertSingleError(ListTenantsQueries.With(new ListTenantsRequestDto { SortBy = sortBy }), "sort_by", Message.TenantSortByInvalid);
    }

    [Theory]
    [InlineData("ascending")]
    [InlineData("0")]
    public void Validate_UnknownSortOrder_FailsOnSortOrder(string sortOrder)
    {
        AssertSingleError(ListTenantsQueries.With(new ListTenantsRequestDto { SortOrder = sortOrder }), "sort_order", Message.SortOrderInvalid);
    }

    [Theory]
    [InlineData("800197268-4")]
    [InlineData("80.019.726")]
    public void Validate_DocumentNumberWithNonDigits_FailsOnDocumentNumber(string documentNumber)
    {
        AssertSingleError(
            ListTenantsQueries.With(new ListTenantsRequestDto { DocumentNumber = documentNumber }),
            "document_number",
            Message.TenantDocumentNumberFilterInvalid);
    }

    [Fact]
    public void Validate_NameTooLong_FailsOnName()
    {
        var result = _validator.Validate(ListTenantsQueries.With(new ListTenantsRequestDto { Name = new string('a', 201) }));

        Assert.Equal("name", Assert.Single(result.Errors).PropertyName);
    }

    private void AssertSingleError(ListTenantsQuery query, string field, string message)
    {
        var error = Assert.Single(_validator.Validate(query).Errors);
        Assert.Equal(field, error.PropertyName);
        Assert.Equal(message, error.ErrorMessage);
    }
}
