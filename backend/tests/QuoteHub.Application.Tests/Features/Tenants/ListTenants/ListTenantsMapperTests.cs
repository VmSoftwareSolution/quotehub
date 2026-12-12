using QuoteHub.Application.Common.Pagination;
using QuoteHub.Application.Features.Tenants.ListTenants.Dtos;
using QuoteHub.Application.Features.Tenants.ListTenants.Mappers;
using QuoteHub.Application.Interfaces;
using QuoteHub.Domain.Entities;
using QuoteHub.Domain.Enums;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Tests.Features.Tenants.ListTenants;

public class ListTenantsMapperTests
{
    [Fact]
    public void ToCriteria_WithoutFilters_ListsNewestFirstOnFirstPage()
    {
        var criteria = ListTenantsQueries.Default().Filter.ToCriteria();

        Assert.Equal(new PageCriteria(1, 20), criteria.Page);
        Assert.Null(criteria.Name);
        Assert.Null(criteria.DocumentNumber);
        Assert.Null(criteria.IsActive);
        Assert.Equal(TenantSortField.CreatedAt, criteria.SortBy);
        Assert.Equal(SortDirection.Desc, criteria.SortOrder);
    }

    [Fact]
    public void ToCriteria_NormalizesFiltersAndParsesSort()
    {
        var criteria = new ListTenantsRequestDto
        {
            Page = 2,
            PageSize = 50,
            Name = "  acme ",
            DocumentNumber = " 800197268 ",
            IsActive = false,
            SortBy = "Document_Number",
            SortOrder = "DESC",
        }.ToCriteria();

        Assert.Equal(new PageCriteria(2, 50), criteria.Page);
        Assert.Equal("acme", criteria.Name);
        Assert.Equal("800197268", criteria.DocumentNumber);
        Assert.False(criteria.IsActive);
        Assert.Equal(TenantSortField.DocumentNumber, criteria.SortBy);
        Assert.Equal(SortDirection.Desc, criteria.SortOrder);
    }

    [Theory]
    [InlineData("name", TenantSortField.Name)]
    [InlineData("status", TenantSortField.Status)]
    [InlineData("document_number", TenantSortField.DocumentNumber)]
    public void ToCriteria_SortByWithoutOrder_DefaultsToAscending(string sortBy, TenantSortField expected)
    {
        var criteria = new ListTenantsRequestDto { SortBy = sortBy }.ToCriteria();

        Assert.Equal(expected, criteria.SortBy);
        Assert.Equal(SortDirection.Asc, criteria.SortOrder);
    }

    [Fact]
    public void ToCriteria_BlankFilters_AreIgnored()
    {
        var criteria = new ListTenantsRequestDto { Name = "  ", DocumentNumber = "" }.ToCriteria();

        Assert.Null(criteria.Name);
        Assert.Null(criteria.DocumentNumber);
    }

    [Fact]
    public void ToResult_MapsTenantSummaryAndPaging()
    {
        var acme = ListTenantsQueries.Acme();
        var tenants = new PagedEntities<TenantEntity>([acme], 41);

        var result = tenants.ToResult(new ListTenantsRequestDto { Page = 3 }.ToCriteria());

        Assert.Equal(Message.TenantsListed, result.Message);
        Assert.Equal(3, result.Results.Page);
        Assert.Equal(20, result.Results.PageSize);
        Assert.Equal(41, result.Results.TotalCount);
        Assert.Equal(3, result.Results.TotalPages);
        var summary = Assert.Single(result.Results.Items);
        Assert.Equal(acme.Id, summary.Id);
        Assert.Equal(PersonType.Juridica, summary.PersonType);
        Assert.Equal("Acme", summary.DisplayName);
        Assert.Equal("Acme S.A.S.", summary.LegalName);
        Assert.Equal(DocumentType.NIT, summary.DocumentType);
        Assert.Equal("800197268", summary.DocumentNumber);
        Assert.Equal(4, summary.VerificationDigit);
        Assert.True(summary.RequireApprovalForPdf);
        Assert.True(summary.IsActive);
        Assert.Equal(ListTenantsQueries.CreatedAt, summary.CreatedAt);
    }

    [Fact]
    public void ToResult_NoTenants_ReturnsEmptyPageWithZeroTotals()
    {
        var result = new PagedEntities<TenantEntity>([], 0).ToResult(ListTenantsQueries.Default().Filter.ToCriteria());

        Assert.Empty(result.Results.Items);
        Assert.Equal(0, result.Results.TotalCount);
        Assert.Equal(0, result.Results.TotalPages);
    }
}
