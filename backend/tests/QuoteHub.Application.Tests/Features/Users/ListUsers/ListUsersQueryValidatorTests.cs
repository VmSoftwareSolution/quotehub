using QuoteHub.Application.Features.Users.ListUsers.Dtos;
using QuoteHub.Application.Features.Users.ListUsers.Queries;
using QuoteHub.Application.Features.Users.ListUsers.Validators;
using QuoteHub.Application.Validation;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Tests.Features.Users.ListUsers;

public class ListUsersQueryValidatorTests
{
    private readonly ListUsersQueryValidator _validator;

    public ListUsersQueryValidatorTests()
    {
        ValidationConventions.Apply();
        _validator = new ListUsersQueryValidator();
    }

    private static ListUsersQuery With(ListUsersRequestDto filter) => new(TenantUserEntities.TenantId, filter);

    [Fact]
    public void Validate_AllFiltersAndSort_IsValid()
    {
        var query = With(new ListUsersRequestDto
        {
            Page = 2,
            PageSize = 50,
            Search = "laura",
            Role = "vendedor",
            IsActive = true,
            SortBy = "email",
            SortOrder = "desc",
        });

        Assert.True(_validator.Validate(query).IsValid);
    }

    [Theory]
    [InlineData("name")]
    [InlineData("email")]
    [InlineData("role")]
    [InlineData("status")]
    [InlineData("created_at")]
    public void Validate_KnownSortBy_IsValid(string sortBy)
    {
        Assert.True(_validator.Validate(With(new ListUsersRequestDto { SortBy = sortBy })).IsValid);
    }

    [Theory]
    [InlineData("document_number")]
    [InlineData("FullName")]
    public void Validate_UnknownSortBy_FailsOnSortBy(string sortBy)
    {
        AssertSingleError(With(new ListUsersRequestDto { SortBy = sortBy }), "sort_by", Message.UserSortByInvalid);
    }

    [Theory]
    [InlineData("super_admin")]
    [InlineData("1")]
    public void Validate_UnknownRole_FailsOnRole(string role)
    {
        AssertSingleError(With(new ListUsersRequestDto { Role = role }), "role", Message.UserRoleFilterInvalid);
    }

    [Fact]
    public void Validate_PageSizeOutOfRange_FailsOnPageSize()
    {
        AssertSingleError(With(new ListUsersRequestDto { PageSize = 101 }), "page_size", Message.PageSizeInvalid);
    }

    private void AssertSingleError(ListUsersQuery query, string field, string message)
    {
        var error = Assert.Single(_validator.Validate(query).Errors);
        Assert.Equal(field, error.PropertyName);
        Assert.Equal(message, error.ErrorMessage);
    }
}
