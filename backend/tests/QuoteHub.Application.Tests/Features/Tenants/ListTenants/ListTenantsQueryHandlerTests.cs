using NSubstitute;
using QuoteHub.Application.Common.Pagination;
using QuoteHub.Application.Features.Tenants.ListTenants.Dtos;
using QuoteHub.Application.Features.Tenants.ListTenants.Queries;
using QuoteHub.Application.Interfaces;
using QuoteHub.Domain.Entities;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Tests.Features.Tenants.ListTenants;

public class ListTenantsQueryHandlerTests
{
    private readonly ITenantRepository _tenantRepository = Substitute.For<ITenantRepository>();
    private readonly ListTenantsQueryHandler _handler;

    public ListTenantsQueryHandlerTests()
    {
        _handler = new ListTenantsQueryHandler(_tenantRepository);
    }

    [Fact]
    public async Task Handle_QueriesRepositoryWithNormalizedCriteriaAndReturnsPage()
    {
        var acme = ListTenantsQueries.Acme();
        var expected = new TenantListCriteria
        {
            Page = new PageCriteria(2, 10),
            Name = "acme",
            IsActive = true,
            SortBy = TenantSortField.Name,
            SortOrder = SortDirection.Desc,
        };
        _tenantRepository.ListAsync(expected, Arg.Any<CancellationToken>()).Returns(new PagedEntities<TenantEntity>([acme], 11));

        var result = await _handler.Handle(
            ListTenantsQueries.With(new ListTenantsRequestDto { Page = 2, PageSize = 10, Name = " acme ", IsActive = true, SortBy = "name", SortOrder = "desc" }),
            CancellationToken.None);

        Assert.Equal(Message.TenantsListed, result.Message);
        Assert.Equal(acme.Id, Assert.Single(result.Results.Items).Id);
        Assert.Equal(11, result.Results.TotalCount);
        Assert.Equal(2, result.Results.TotalPages);
    }

    [Fact]
    public async Task Handle_NoTenants_ReturnsEmptyPage()
    {
        _tenantRepository.ListAsync(Arg.Any<TenantListCriteria>(), Arg.Any<CancellationToken>())
            .Returns(new PagedEntities<TenantEntity>([], 0));

        var result = await _handler.Handle(ListTenantsQueries.Default(), CancellationToken.None);

        Assert.Empty(result.Results.Items);
        Assert.Equal(1, result.Results.Page);
        Assert.Equal(20, result.Results.PageSize);
    }
}
