using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using QuoteHub.Application.Common.Responses;
using QuoteHub.Application.Features.Tenants.DeleteTenant.Commands;
using QuoteHub.Application.Features.Tenants.DeleteTenant.Dtos;
using QuoteHub.Application.Features.Tenants.GetTenant.Dtos;
using QuoteHub.Application.Features.Tenants.GetTenant.Queries;
using QuoteHub.Application.Features.Tenants.UpdateTenant.Commands;
using QuoteHub.Application.Features.Tenants.UpdateTenant.Dtos;
using QuoteHub.Domain.Enums;
using QuoteHub.Domain.Exceptions;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Api.Tests.Controllers;

public class TenantsDetailControllerTests(QuoteHubApiFactory factory) : IClassFixture<QuoteHubApiFactory>
{
    private readonly QuoteHubApiFactory _factory = factory;

    private static string Route(Guid tenantId) => $"/api/admin/tenants/{tenantId}";

    private static object Changes(string displayName = "Acme Colombia", bool isActive = true) => new
    {
        display_name = displayName,
        legal_name = "Acme Colombia S.A.S.",
        ruts = new[] { "8001972684" },
        require_approval_for_pdf = true,
        is_active = isActive,
    };

    public static TheoryData<string> Methods() => ["GET", "PUT", "DELETE"];

    private static HttpRequestMessage Request(string method, Guid tenantId) => new(new HttpMethod(method), Route(tenantId))
    {
        Content = method == "PUT" ? JsonContent.Create(Changes()) : null,
    };

    [Theory]
    [MemberData(nameof(Methods))]
    public async Task AnyMethod_WithoutToken_Returns401(string method)
    {
        var response = await _factory.CreateClient().SendAsync(Request(method, Guid.CreateVersion7()));

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Theory]
    [MemberData(nameof(Methods))]
    public async Task AnyMethod_WithTenantRole_Returns403(string method)
    {
        var response = await _factory.CreateClientWithRoles("admin").SendAsync(Request(method, Guid.CreateVersion7()));

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Get_AsSuperAdmin_Returns200WithRuts()
    {
        var tenantId = Guid.CreateVersion7();
        var detail = new TenantDetailDto
        {
            Id = tenantId,
            PersonType = PersonType.Juridica,
            DisplayName = "Acme",
            LegalName = "Acme S.A.S.",
            DocumentType = DocumentType.NIT,
            DocumentNumber = "800197268",
            VerificationDigit = 4,
            Ruts = ["8001972684"],
            RequireApprovalForPdf = true,
            IsActive = true,
            CreatedAt = new DateTimeOffset(2026, 12, 12, 10, 0, 0, TimeSpan.Zero),
        };
        _factory.GetTenantHandler.Handle(Arg.Is<GetTenantQuery>(q => q.TenantId == tenantId), Arg.Any<CancellationToken>())
            .Returns(ResultDto<TenantDetailDto>.Success(detail, Message.TenantRetrieved));

        var response = await _factory.CreateClientWithRoles("super_admin").GetAsync(Route(tenantId));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var results = (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("results");
        Assert.Equal("juridica", results.GetProperty("person_type").GetString());
        Assert.Equal("nit", results.GetProperty("document_type").GetString());
        Assert.Equal("8001972684", results.GetProperty("ruts")[0].GetString());
        Assert.True(results.GetProperty("is_active").GetBoolean());
    }

    [Fact]
    public async Task Get_UnknownTenant_Returns404WithCode()
    {
        var tenantId = Guid.CreateVersion7();
        _factory.GetTenantHandler.Handle(Arg.Is<GetTenantQuery>(q => q.TenantId == tenantId), Arg.Any<CancellationToken>())
            .ThrowsAsync(new NotFoundException(ErrorCode.TenantNotFound, Message.TenantNotFound));

        var response = await _factory.CreateClientWithRoles("super_admin").GetAsync(Route(tenantId));

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(ErrorCode.TenantNotFound, problem.GetProperty("code").GetString());
        Assert.Equal(Message.TenantNotFound, problem.GetProperty("title").GetString());
    }

    [Fact]
    public async Task Get_IdThatIsNotAGuid_Returns404()
    {
        var response = await _factory.CreateClientWithRoles("super_admin").GetAsync("/api/admin/tenants/acme");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Put_AsSuperAdmin_SendsRouteIdAndBodyToHandler()
    {
        var tenantId = Guid.CreateVersion7();
        _factory.UpdateTenantHandler
            .Handle(
                Arg.Is<UpdateTenantCommand>(c =>
                    c.TenantId == tenantId
                    && c.Tenant.DisplayName == "Acme Colombia"
                    && c.Tenant.Ruts!.SequenceEqual(new[] { "8001972684" })
                    && c.Tenant.RequireApprovalForPdf
                    && !c.Tenant.IsActive),
                Arg.Any<CancellationToken>())
            .Returns(ResultDto<UpdateTenantResponseDto>.Success(new UpdateTenantResponseDto(tenantId), Message.TenantUpdated));

        var response = await _factory.CreateClientWithRoles("super_admin").PutAsJsonAsync(Route(tenantId), Changes(isActive: false));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(Message.TenantUpdated, body.GetProperty("message").GetString());
        Assert.Equal(tenantId, body.GetProperty("results").GetProperty("tenant_id").GetGuid());
    }

    [Fact]
    public async Task Put_InvalidPayload_Returns400WithoutReachingHandler()
    {
        var tenantId = Guid.CreateVersion7();

        var response = await _factory.CreateClientWithRoles("super_admin").PutAsJsonAsync(Route(tenantId), Changes(displayName: " "));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(ErrorCode.ValidationFailed, problem.GetProperty("code").GetString());
        Assert.True(problem.GetProperty("errors").TryGetProperty("display_name", out _));
        await _factory.UpdateTenantHandler.DidNotReceive()
            .Handle(Arg.Is<UpdateTenantCommand>(c => c.TenantId == tenantId), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Put_LegalNameOnNaturalPerson_Returns400OnLegalName()
    {
        var tenantId = Guid.CreateVersion7();
        _factory.TenantRepository.FindPersonTypeAsync(tenantId, Arg.Any<CancellationToken>()).Returns(PersonType.Natural);

        var response = await _factory.CreateClientWithRoles("super_admin").PutAsJsonAsync(Route(tenantId), Changes());

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(Message.TenantLegalNameNotAllowed, problem.GetProperty("errors").GetProperty("legal_name")[0].GetString());
    }

    [Fact]
    public async Task Put_MissingStatus_Returns400InsteadOfDeactivatingSilently()
    {
        var tenantId = Guid.CreateVersion7();

        var response = await _factory.CreateClientWithRoles("super_admin").PutAsJsonAsync(Route(tenantId), new
        {
            display_name = "Acme",
            require_approval_for_pdf = false,
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(ErrorCode.ValidationFailed, problem.GetProperty("code").GetString());
        await _factory.UpdateTenantHandler.DidNotReceive()
            .Handle(Arg.Is<UpdateTenantCommand>(c => c.TenantId == tenantId), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Delete_AsSuperAdmin_Returns200WithMessage()
    {
        var tenantId = Guid.CreateVersion7();
        _factory.DeleteTenantHandler.Handle(Arg.Is<DeleteTenantCommand>(c => c.TenantId == tenantId), Arg.Any<CancellationToken>())
            .Returns(ResultDto<DeleteTenantResponseDto>.Success(new DeleteTenantResponseDto(tenantId), Message.TenantDeleted));

        var response = await _factory.CreateClientWithRoles("super_admin").DeleteAsync(Route(tenantId));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(Message.TenantDeleted, body.GetProperty("message").GetString());
        Assert.Equal(tenantId, body.GetProperty("results").GetProperty("tenant_id").GetGuid());
    }

    [Fact]
    public async Task Delete_AlreadyInactive_Returns409WithCode()
    {
        var tenantId = Guid.CreateVersion7();
        _factory.DeleteTenantHandler.Handle(Arg.Is<DeleteTenantCommand>(c => c.TenantId == tenantId), Arg.Any<CancellationToken>())
            .ThrowsAsync(new ConflictException(ErrorCode.TenantAlreadyInactive, Message.TenantAlreadyInactive));

        var response = await _factory.CreateClientWithRoles("super_admin").DeleteAsync(Route(tenantId));

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(ErrorCode.TenantAlreadyInactive, problem.GetProperty("code").GetString());
    }
}
