using QuoteHub.Application.Common.Pagination;
using QuoteHub.Application.Features.Users.ListUsers.Dtos;
using QuoteHub.Application.Features.Users.ListUsers.Mappers;
using QuoteHub.Application.Interfaces;
using QuoteHub.Domain.Enums;

namespace QuoteHub.Application.Tests.Features.Users.ListUsers;

public class ListUsersMapperTests
{
    [Fact]
    public void ToCriteria_WithoutFilters_UsesNewestFirstAndDefaultPage()
    {
        var criteria = new ListUsersRequestDto().ToCriteria(TenantUserEntities.TenantId);

        Assert.Equal(TenantUserEntities.TenantId, criteria.TenantId);
        Assert.Equal(new PageCriteria(PaginationLimits.FirstPage, PaginationLimits.DefaultPageSize), criteria.Page);
        Assert.Equal(UserSortField.CreatedAt, criteria.SortBy);
        Assert.Equal(SortDirection.Desc, criteria.SortOrder);
        Assert.Null(criteria.Search);
        Assert.Null(criteria.Role);
    }

    [Fact]
    public void ToCriteria_WithFilters_ParsesRoleAndTrimsSearch()
    {
        var criteria = new ListUsersRequestDto { Search = "  laura ", Role = "Supervisor", IsActive = false, SortBy = "name" }
            .ToCriteria(TenantUserEntities.TenantId);

        Assert.Equal("laura", criteria.Search);
        Assert.Equal(UserRole.Supervisor, criteria.Role);
        Assert.False(criteria.IsActive);
        Assert.Equal(UserSortField.Name, criteria.SortBy);
        Assert.Equal(SortDirection.Asc, criteria.SortOrder);
    }

    [Fact]
    public void ToResult_MapsUsersAndPaging()
    {
        var user = TenantUserEntities.Vendedor("kc-1");
        var criteria = new ListUsersRequestDto { Page = 1, PageSize = 10 }.ToCriteria(TenantUserEntities.TenantId);

        var result = new PagedEntities<Domain.Entities.TenantUserEntity>([user], 11).ToResult(criteria);

        var summary = Assert.Single(result.Results.Items);
        Assert.Equal(user.Id, summary.Id);
        Assert.Equal(user.DocumentNumber, summary.DocumentNumber);
        Assert.Equal(UserRole.Vendedor, summary.Role);
        Assert.Equal(2, result.Results.TotalPages);
    }
}
