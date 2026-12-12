using QuoteHub.Application.Common.Pagination;
using QuoteHub.Application.Features.QuoteReasons.ListQuoteReasons.Dtos;
using QuoteHub.Application.Features.QuoteReasons.ListQuoteReasons.Mappers;
using QuoteHub.Application.Interfaces;
using QuoteHub.Domain.Entities;

namespace QuoteHub.Application.Tests.Features.QuoteReasons.ListQuoteReasons;

public class ListQuoteReasonsMapperTests
{
    [Fact]
    public void ToCriteria_WithoutFilters_SortsByNameAscendingWithDefaultPage()
    {
        var criteria = new ListQuoteReasonsRequestDto().ToCriteria(QuoteReasonEntities.TenantId);

        Assert.Equal(QuoteReasonEntities.TenantId, criteria.TenantId);
        Assert.Equal(new PageCriteria(PaginationLimits.FirstPage, PaginationLimits.DefaultPageSize), criteria.Page);
        Assert.Equal(QuoteReasonSortField.Name, criteria.SortBy);
        Assert.Equal(SortDirection.Asc, criteria.SortOrder);
        Assert.Null(criteria.Search);
        Assert.Null(criteria.IsActive);
    }

    [Fact]
    public void ToCriteria_SortByCreatedAt_DefaultsToNewestFirst()
    {
        var criteria = new ListQuoteReasonsRequestDto { SortBy = "created_at" }.ToCriteria(QuoteReasonEntities.TenantId);

        Assert.Equal(QuoteReasonSortField.CreatedAt, criteria.SortBy);
        Assert.Equal(SortDirection.Desc, criteria.SortOrder);
    }

    [Fact]
    public void ToCriteria_WithFilters_TrimsSearchAndKeepsStatus()
    {
        var criteria = new ListQuoteReasonsRequestDto { Search = "  rep ", IsActive = true, SortBy = "abbreviation", SortOrder = "desc" }
            .ToCriteria(QuoteReasonEntities.TenantId);

        Assert.Equal("rep", criteria.Search);
        Assert.True(criteria.IsActive);
        Assert.Equal(QuoteReasonSortField.Abbreviation, criteria.SortBy);
        Assert.Equal(SortDirection.Desc, criteria.SortOrder);
    }

    [Fact]
    public void ToResult_MapsReasonsAndPaging()
    {
        var quoteReason = QuoteReasonEntities.Repuestos();
        var criteria = new ListQuoteReasonsRequestDto { Page = 1, PageSize = 10 }.ToCriteria(QuoteReasonEntities.TenantId);

        var result = new PagedEntities<QuoteReasonEntity>([quoteReason], 11).ToResult(criteria);

        var summary = Assert.Single(result.Results.Items);
        Assert.Equal(quoteReason.Id, summary.Id);
        Assert.Equal("RE", summary.Abbreviation);
        Assert.Equal(quoteReason.Description, summary.Description);
        Assert.Equal(2, result.Results.TotalPages);
    }
}
