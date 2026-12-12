using QuoteHub.Application.Common.Pagination;
using QuoteHub.Application.Features.Clients.ListClients.Dtos;
using QuoteHub.Application.Features.Clients.ListClients.Mappers;
using QuoteHub.Application.Interfaces;
using QuoteHub.Domain.Entities;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Tests.Features.Clients.ListClients;

public class ListClientsMapperTests
{
    [Fact]
    public void ToCriteria_WithoutFilters_SortsByNameAscendingWithDefaultPage()
    {
        var criteria = new ListClientsRequestDto().ToCriteria(ClientEntities.TenantId);

        Assert.Equal(ClientEntities.TenantId, criteria.TenantId);
        Assert.Equal(new PageCriteria(PaginationLimits.FirstPage, PaginationLimits.DefaultPageSize), criteria.Page);
        Assert.Equal(ClientSortField.Name, criteria.SortBy);
        Assert.Equal(SortDirection.Asc, criteria.SortOrder);
        Assert.Null(criteria.Search);
        Assert.Null(criteria.IsActive);
    }

    [Fact]
    public void ToCriteria_SortByCreatedAt_DefaultsToNewestFirst()
    {
        var criteria = new ListClientsRequestDto { SortBy = "created_at" }.ToCriteria(ClientEntities.TenantId);

        Assert.Equal(ClientSortField.CreatedAt, criteria.SortBy);
        Assert.Equal(SortDirection.Desc, criteria.SortOrder);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void ToCriteria_BlankSearch_IgnoresIt(string search)
    {
        Assert.Null(new ListClientsRequestDto { Search = search }.ToCriteria(ClientEntities.TenantId).Search);
    }

    [Fact]
    public void ToCriteria_WithFilters_TrimsSearchAndKeepsStatusAndOrder()
    {
        var criteria = new ListClientsRequestDto { Search = "  acme ", IsActive = false, SortBy = "city", SortOrder = "desc" }
            .ToCriteria(ClientEntities.TenantId);

        Assert.Equal("acme", criteria.Search);
        Assert.False(criteria.IsActive);
        Assert.Equal(ClientSortField.City, criteria.SortBy);
        Assert.Equal(SortDirection.Desc, criteria.SortOrder);
    }

    [Fact]
    public void ToResult_MapsClientsAndPaging()
    {
        var client = ClientEntities.Acme();
        var criteria = new ListClientsRequestDto { Page = 1, PageSize = 10 }.ToCriteria(ClientEntities.TenantId);

        var result = new PagedEntities<ClientEntity>([client], 11).ToResult(criteria);

        Assert.Equal(Message.ClientsListed, result.Message);
        var summary = Assert.Single(result.Results.Items);
        Assert.Equal(client.Id, summary.Id);
        Assert.Equal(client.Name, summary.Name);
        Assert.Equal(client.DocumentType, summary.DocumentType);
        Assert.Equal(client.DocumentNumber, summary.DocumentNumber);
        Assert.Equal(client.VerificationDigit, summary.VerificationDigit);
        Assert.Equal(client.City, summary.City);
        Assert.Equal(client.ContactName, summary.ContactName);
        Assert.True(summary.IsActive);
        Assert.Equal(2, result.Results.TotalPages);
    }
}
