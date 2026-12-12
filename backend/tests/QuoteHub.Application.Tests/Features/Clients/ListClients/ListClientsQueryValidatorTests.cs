using QuoteHub.Application.Features.Clients.ListClients.Dtos;
using QuoteHub.Application.Features.Clients.ListClients.Queries;
using QuoteHub.Application.Features.Clients.ListClients.Validators;
using QuoteHub.Application.Validation;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Tests.Features.Clients.ListClients;

public class ListClientsQueryValidatorTests
{
    private readonly ListClientsQueryValidator _validator;

    public ListClientsQueryValidatorTests()
    {
        ValidationConventions.Apply();
        _validator = new ListClientsQueryValidator();
    }

    private static ListClientsQuery With(ListClientsRequestDto filter) => new(ClientEntities.TenantId, filter);

    [Theory]
    [InlineData("name")]
    [InlineData("city")]
    [InlineData("status")]
    [InlineData("created_at")]
    public void Validate_KnownSortBy_IsValid(string sortBy)
    {
        Assert.True(_validator.Validate(With(new ListClientsRequestDto { SortBy = sortBy, SortOrder = "asc", Search = "acme" })).IsValid);
    }

    [Theory]
    [InlineData("document_number")]
    [InlineData("contact_email")]
    [InlineData("Name1")]
    public void Validate_UnknownSortBy_FailsOnSortBy(string sortBy)
    {
        var error = Assert.Single(_validator.Validate(With(new ListClientsRequestDto { SortBy = sortBy })).Errors);

        Assert.Equal("sort_by", error.PropertyName);
        Assert.Equal(Message.ClientSortByInvalid, error.ErrorMessage);
    }

    [Fact]
    public void Validate_SearchTooLong_FailsOnSearch()
    {
        var error = Assert.Single(_validator.Validate(With(new ListClientsRequestDto { Search = new string('a', ClientRules.MaxNameLength + 1) })).Errors);

        Assert.Equal("search", error.PropertyName);
    }

    [Fact]
    public void Validate_PageSizeOutOfRange_FailsOnPageSize()
    {
        var error = Assert.Single(_validator.Validate(With(new ListClientsRequestDto { PageSize = 101 })).Errors);

        Assert.Equal("page_size", error.PropertyName);
    }
}
