using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using NSubstitute;
using QuoteHub.Application.Common.Pagination;
using QuoteHub.Application.Common.Responses;
using QuoteHub.Application.Features.Tenants.ListTenants.Dtos;
using QuoteHub.Application.Features.Tenants.ListTenants.Queries;
using QuoteHub.Application.Interfaces;
using QuoteHub.Domain.Enums;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Api.Tests.Controllers;

public class TenantsListControllerTests(QuoteHubApiFactory factory) : IClassFixture<QuoteHubApiFactory>
{
    private const string Route = "/api/admin/tenants";

    private readonly QuoteHubApiFactory _factory = factory;

    private static readonly TenantSummaryDto Acme = new()
    {
        Id = Guid.CreateVersion7(),
        PersonType = PersonType.Juridica,
        DisplayName = "Acme",
        LegalName = "Acme S.A.S.",
        DocumentType = DocumentType.NIT,
        DocumentNumber = "800197268",
        VerificationDigit = 4,
        RequireApprovalForPdf = true,
        IsActive = true,
        CreatedAt = new DateTimeOffset(2026, 12, 12, 10, 0, 0, TimeSpan.Zero),
    };

    [Fact]
    public async Task Get_WithoutToken_Returns401()
    {
        var response = await _factory.CreateClient().GetAsync(Route);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Theory]
    [InlineData("admin")]
    [InlineData("supervisor")]
    [InlineData("vendedor")]
    public async Task Get_WithTenantRole_Returns403(string role)
    {
        var response = await _factory.CreateClientWithRoles(role).GetAsync(Route);

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Get_AsSuperAdmin_BindsSnakeCaseQueryAndReturnsPagedEnvelope()
    {
        _factory.ListTenantsHandler
            .Handle(Arg.Is<ListTenantsQuery>(q => q.Filter.Page == 2
                && q.Filter.PageSize == 5
                && q.Filter.Name == "acme"
                && q.Filter.DocumentNumber == "800197268"
                && q.Filter.IsActive == true
                && q.Filter.SortBy == "document_number"
                && q.Filter.SortOrder == "desc"), Arg.Any<CancellationToken>())
            .Returns(ResultDto<PagedResultDto<TenantSummaryDto>>.Success(
                PagedResultDto<TenantSummaryDto>.Create([Acme], new PageCriteria(2, 5), 6),
                Message.TenantsListed));

        var response = await _factory.CreateClientWithRoles("super_admin").GetAsync($"{Route}?page=2&page_size=5&name=acme&document_number=800197268&is_active=true&sort_by=document_number&sort_order=desc");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(Message.TenantsListed, body.GetProperty("message").GetString());
        var results = body.GetProperty("results");
        Assert.Equal(2, results.GetProperty("page").GetInt32());
        Assert.Equal(5, results.GetProperty("page_size").GetInt32());
        Assert.Equal(6, results.GetProperty("total_count").GetInt32());
        Assert.Equal(2, results.GetProperty("total_pages").GetInt32());
        var tenant = Assert.Single(results.GetProperty("items").EnumerateArray());
        Assert.Equal(Acme.Id, tenant.GetProperty("id").GetGuid());
        Assert.Equal("juridica", tenant.GetProperty("person_type").GetString());
        Assert.Equal("nit", tenant.GetProperty("document_type").GetString());
        Assert.Equal("Acme S.A.S.", tenant.GetProperty("legal_name").GetString());
        Assert.True(tenant.GetProperty("require_approval_for_pdf").GetBoolean());
        Assert.True(tenant.GetProperty("is_active").GetBoolean());
    }

    [Fact]
    public async Task Get_UnknownSortBy_Returns400OnSortBy()
    {
        var response = await _factory.CreateClientWithRoles("super_admin").GetAsync($"{Route}?sort_by=legal_name&sort_order=up");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var errors = (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("errors");
        Assert.Equal(Message.TenantSortByInvalid, errors.GetProperty("sort_by")[0].GetString());
        Assert.Equal(Message.SortOrderInvalid, errors.GetProperty("sort_order")[0].GetString());
    }

    [Fact]
    public async Task Get_PageSizeOutOfRange_Returns400OnPageSizeWithoutCallingHandler()
    {
        var response = await _factory.CreateClientWithRoles("super_admin").GetAsync($"{Route}?page_size=500");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(ErrorCode.ValidationFailed, problem.GetProperty("code").GetString());
        Assert.Equal(Message.PageSizeInvalid, problem.GetProperty("errors").GetProperty("page_size")[0].GetString());
        await _factory.ListTenantsHandler.DidNotReceive()
            .Handle(Arg.Is<ListTenantsQuery>(q => q.Filter.PageSize == 500), Arg.Any<CancellationToken>());
    }
}
