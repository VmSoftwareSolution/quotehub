using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using QuoteHub.Application.Common.Pagination;
using QuoteHub.Application.Common.Responses;
using QuoteHub.Application.Features.QuoteReasons.CreateQuoteReason.Commands;
using QuoteHub.Application.Features.QuoteReasons.CreateQuoteReason.Dtos;
using QuoteHub.Application.Features.QuoteReasons.DeleteQuoteReason.Commands;
using QuoteHub.Application.Features.QuoteReasons.DeleteQuoteReason.Dtos;
using QuoteHub.Application.Features.QuoteReasons.GetQuoteReason.Dtos;
using QuoteHub.Application.Features.QuoteReasons.GetQuoteReason.Queries;
using QuoteHub.Application.Features.QuoteReasons.ListQuoteReasons.Dtos;
using QuoteHub.Application.Features.QuoteReasons.ListQuoteReasons.Queries;
using QuoteHub.Application.Features.QuoteReasons.UpdateQuoteReason.Commands;
using QuoteHub.Application.Features.QuoteReasons.UpdateQuoteReason.Dtos;
using QuoteHub.Domain.Enums;
using QuoteHub.Domain.Exceptions;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Api.Tests.Controllers;

public class QuoteReasonsControllerTests(QuoteHubApiFactory factory) : IClassFixture<QuoteHubApiFactory>
{
    private readonly QuoteHubApiFactory _factory = factory;

    private static string Route(Guid tenantId) => $"/api/tenants/{tenantId}/quote-reasons";

    private static string Route(Guid tenantId, Guid quoteReasonId) => $"{Route(tenantId)}/{quoteReasonId}";

    private static object NewReason(string abbreviation = "RE") => new
    {
        name = "Repuestos",
        abbreviation,
        description = "Venta de repuestos para equipos del cliente.",
    };

    private static object Changes(bool isActive = true) => new
    {
        name = "Repuestos",
        abbreviation = "RE",
        description = "Venta de repuestos.",
        is_active = isActive,
    };

    public static TheoryData<string, bool> Endpoints() => new()
    {
        { "POST", false },
        { "GET", false },
        { "GET", true },
        { "PUT", true },
        { "DELETE", true },
    };

    public static TheoryData<UserRole> TenantRoles() => new() { UserRole.Admin, UserRole.Supervisor, UserRole.Vendedor };

    private static HttpRequestMessage Request(string method, bool withId, Guid tenantId) =>
        new(new HttpMethod(method), withId ? Route(tenantId, Guid.CreateVersion7()) : Route(tenantId))
        {
            Content = method switch
            {
                "POST" => JsonContent.Create(NewReason()),
                "PUT" => JsonContent.Create(Changes()),
                _ => null,
            },
        };

    private HttpClient MemberOf(Guid tenantId, UserRole role = UserRole.Vendedor)
    {
        var subject = $"kc-{Guid.NewGuid()}";
        _factory.TenantUserRepository.FindActiveRoleAsync(tenantId, subject, Arg.Any<CancellationToken>()).Returns(role);
        return _factory.CreateClientFor(subject, role.ToString().ToLowerInvariant());
    }

    [Theory]
    [MemberData(nameof(Endpoints))]
    public async Task AnyEndpoint_WithoutToken_Returns401(string method, bool withId)
    {
        var response = await _factory.CreateClient().SendAsync(Request(method, withId, Guid.CreateVersion7()));

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Theory]
    [MemberData(nameof(Endpoints))]
    public async Task AnyEndpoint_MemberOfAnotherTenant_Returns403(string method, bool withId)
    {
        var client = MemberOf(Guid.CreateVersion7(), UserRole.Admin);

        var response = await client.SendAsync(Request(method, withId, Guid.CreateVersion7()));

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task List_SuperAdminWithoutMembership_Returns403()
    {
        var response = await _factory.CreateClientFor($"kc-{Guid.NewGuid()}", "super_admin").GetAsync(Route(Guid.CreateVersion7()));

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Theory]
    [MemberData(nameof(TenantRoles))]
    public async Task Create_AnyRoleOfTheTenant_Returns201(UserRole role)
    {
        var tenantId = Guid.CreateVersion7();
        var quoteReasonId = Guid.CreateVersion7();
        _factory.CreateQuoteReasonHandler.Handle(Arg.Is<CreateQuoteReasonCommand>(c => c.TenantId == tenantId), Arg.Any<CancellationToken>())
            .Returns(ResultDto<CreateQuoteReasonResponseDto>.Success(new CreateQuoteReasonResponseDto(quoteReasonId), Message.QuoteReasonCreated));

        var response = await MemberOf(tenantId, role).PostAsJsonAsync(Route(tenantId), NewReason());

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(Message.QuoteReasonCreated, body.GetProperty("message").GetString());
        Assert.Equal(quoteReasonId, body.GetProperty("results").GetProperty("quote_reason_id").GetGuid());
        await _factory.CreateQuoteReasonHandler.Received(1).Handle(
            Arg.Is<CreateQuoteReasonCommand>(c => c.TenantId == tenantId && c.QuoteReason.Name == "Repuestos" && c.QuoteReason.Abbreviation == "RE"),
            Arg.Any<CancellationToken>());
    }

    [Theory]
    [InlineData("R")]
    [InlineData("RES")]
    [InlineData("R1")]
    public async Task Create_AbbreviationNotTwoLetters_Returns400OnAbbreviation(string abbreviation)
    {
        var tenantId = Guid.CreateVersion7();

        var response = await MemberOf(tenantId).PostAsJsonAsync(Route(tenantId), NewReason(abbreviation));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(ErrorCode.ValidationFailed, problem.GetProperty("code").GetString());
        Assert.Equal(Message.QuoteReasonAbbreviationInvalid, problem.GetProperty("errors").GetProperty("abbreviation")[0].GetString());
    }

    [Fact]
    public async Task Create_WithoutDescription_Returns400OnDescription()
    {
        var tenantId = Guid.CreateVersion7();

        var response = await MemberOf(tenantId).PostAsJsonAsync(Route(tenantId), new { name = "Repuestos", abbreviation = "RE", description = "" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(Message.QuoteReasonDescriptionRequired, problem.GetProperty("errors").GetProperty("description")[0].GetString());
    }

    [Fact]
    public async Task Create_AbbreviationInUse_Returns409()
    {
        var tenantId = Guid.CreateVersion7();
        _factory.CreateQuoteReasonHandler.Handle(Arg.Is<CreateQuoteReasonCommand>(c => c.TenantId == tenantId), Arg.Any<CancellationToken>())
            .ThrowsAsync(new ConflictException(ErrorCode.QuoteReasonAbbreviationAlreadyRegistered, Message.QuoteReasonAbbreviationAlreadyRegistered));

        var response = await MemberOf(tenantId).PostAsJsonAsync(Route(tenantId), NewReason());

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal(
            ErrorCode.QuoteReasonAbbreviationAlreadyRegistered,
            (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("code").GetString());
    }

    [Theory]
    [MemberData(nameof(TenantRoles))]
    public async Task List_AnyRoleOfTheTenant_Returns200WithFilters(UserRole role)
    {
        var tenantId = Guid.CreateVersion7();
        var summary = new QuoteReasonSummaryDto
        {
            Id = Guid.CreateVersion7(),
            Name = "Repuestos",
            Abbreviation = "RE",
            Description = "Venta de repuestos.",
            IsActive = true,
            CreatedAt = new DateTimeOffset(2026, 12, 12, 10, 0, 0, TimeSpan.Zero),
        };
        _factory.ListQuoteReasonsHandler.Handle(Arg.Is<ListQuoteReasonsQuery>(q => q.TenantId == tenantId), Arg.Any<CancellationToken>())
            .Returns(ResultDto<PagedResultDto<QuoteReasonSummaryDto>>.Success(
                new PagedResultDto<QuoteReasonSummaryDto>([summary], 1, 20, 1, 1), Message.QuoteReasonsListed));

        var response = await MemberOf(tenantId, role).GetAsync($"{Route(tenantId)}?search=rep&is_active=true&sort_by=abbreviation");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var item = (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("results").GetProperty("items")[0];
        Assert.Equal("RE", item.GetProperty("abbreviation").GetString());
        Assert.Equal("Venta de repuestos.", item.GetProperty("description").GetString());
        await _factory.ListQuoteReasonsHandler.Received(1).Handle(
            Arg.Is<ListQuoteReasonsQuery>(q => q.TenantId == tenantId
                && q.Filter.Search == "rep" && q.Filter.IsActive == true && q.Filter.SortBy == "abbreviation"),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Get_AsVendedor_Returns200()
    {
        var tenantId = Guid.CreateVersion7();
        var quoteReasonId = Guid.CreateVersion7();
        var detail = new QuoteReasonDetailDto
        {
            Id = quoteReasonId,
            TenantId = tenantId,
            Name = "Soporte",
            Abbreviation = "SO",
            Description = "Horas de soporte técnico.",
            IsActive = false,
            CreatedAt = new DateTimeOffset(2026, 12, 12, 10, 0, 0, TimeSpan.Zero),
        };
        _factory.GetQuoteReasonHandler.Handle(
                Arg.Is<GetQuoteReasonQuery>(q => q.TenantId == tenantId && q.QuoteReasonId == quoteReasonId), Arg.Any<CancellationToken>())
            .Returns(ResultDto<QuoteReasonDetailDto>.Success(detail, Message.QuoteReasonRetrieved));

        var response = await MemberOf(tenantId).GetAsync(Route(tenantId, quoteReasonId));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var results = (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("results");
        Assert.Equal("SO", results.GetProperty("abbreviation").GetString());
        Assert.False(results.GetProperty("is_active").GetBoolean());
    }

    [Fact]
    public async Task Get_UnknownReason_Returns404()
    {
        var tenantId = Guid.CreateVersion7();
        var quoteReasonId = Guid.CreateVersion7();
        _factory.GetQuoteReasonHandler.Handle(Arg.Is<GetQuoteReasonQuery>(q => q.QuoteReasonId == quoteReasonId), Arg.Any<CancellationToken>())
            .ThrowsAsync(new NotFoundException(ErrorCode.QuoteReasonNotFound, Message.QuoteReasonNotFound));

        var response = await MemberOf(tenantId).GetAsync(Route(tenantId, quoteReasonId));

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal(ErrorCode.QuoteReasonNotFound, (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("code").GetString());
    }

    [Fact]
    public async Task Update_AsSupervisor_SendsTheChanges()
    {
        var tenantId = Guid.CreateVersion7();
        var quoteReasonId = Guid.CreateVersion7();
        _factory.UpdateQuoteReasonHandler.Handle(Arg.Is<UpdateQuoteReasonCommand>(c => c.QuoteReasonId == quoteReasonId), Arg.Any<CancellationToken>())
            .Returns(ResultDto<UpdateQuoteReasonResponseDto>.Success(new UpdateQuoteReasonResponseDto(quoteReasonId), Message.QuoteReasonUpdated));

        var response = await MemberOf(tenantId, UserRole.Supervisor).PutAsJsonAsync(Route(tenantId, quoteReasonId), Changes(isActive: true));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        await _factory.UpdateQuoteReasonHandler.Received(1).Handle(
            Arg.Is<UpdateQuoteReasonCommand>(c => c.TenantId == tenantId && c.QuoteReason.IsActive && c.QuoteReason.Abbreviation == "RE"),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Delete_AsVendedor_Returns200()
    {
        var tenantId = Guid.CreateVersion7();
        var quoteReasonId = Guid.CreateVersion7();
        _factory.DeleteQuoteReasonHandler.Handle(Arg.Is<DeleteQuoteReasonCommand>(c => c.QuoteReasonId == quoteReasonId), Arg.Any<CancellationToken>())
            .Returns(ResultDto<DeleteQuoteReasonResponseDto>.Success(new DeleteQuoteReasonResponseDto(quoteReasonId), Message.QuoteReasonDeleted));

        var response = await MemberOf(tenantId).DeleteAsync(Route(tenantId, quoteReasonId));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(Message.QuoteReasonDeleted, (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("message").GetString());
        await _factory.DeleteQuoteReasonHandler.Received(1).Handle(
            Arg.Is<DeleteQuoteReasonCommand>(c => c.TenantId == tenantId && c.QuoteReasonId == quoteReasonId),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Delete_AlreadyInactive_Returns409()
    {
        var tenantId = Guid.CreateVersion7();
        var quoteReasonId = Guid.CreateVersion7();
        _factory.DeleteQuoteReasonHandler.Handle(Arg.Is<DeleteQuoteReasonCommand>(c => c.QuoteReasonId == quoteReasonId), Arg.Any<CancellationToken>())
            .ThrowsAsync(new ConflictException(ErrorCode.QuoteReasonAlreadyInactive, Message.QuoteReasonAlreadyInactive));

        var response = await MemberOf(tenantId).DeleteAsync(Route(tenantId, quoteReasonId));

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }
}
