using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using QuoteHub.Application.Common.Pagination;
using QuoteHub.Application.Common.Responses;
using QuoteHub.Application.Features.Clients.CreateClient.Commands;
using QuoteHub.Application.Features.Clients.CreateClient.Dtos;
using QuoteHub.Application.Features.Clients.DeleteClient.Commands;
using QuoteHub.Application.Features.Clients.DeleteClient.Dtos;
using QuoteHub.Application.Features.Clients.GetClient.Dtos;
using QuoteHub.Application.Features.Clients.GetClient.Queries;
using QuoteHub.Application.Features.Clients.ListClients.Dtos;
using QuoteHub.Application.Features.Clients.ListClients.Queries;
using QuoteHub.Application.Features.Clients.UpdateClient.Commands;
using QuoteHub.Application.Features.Clients.UpdateClient.Dtos;
using QuoteHub.Domain.Enums;
using QuoteHub.Domain.Exceptions;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Api.Tests.Controllers;

public class ClientsControllerTests(QuoteHubApiFactory factory) : IClassFixture<QuoteHubApiFactory>
{
    private readonly QuoteHubApiFactory _factory = factory;

    private static string Route(Guid tenantId) => $"/api/tenants/{tenantId}/clients";

    private static string Route(Guid tenantId, Guid clientId) => $"{Route(tenantId)}/{clientId}";

    private static object NewClient(int? verificationDigit = 8) => new
    {
        name = "Acme S.A.S.",
        document_type = "nit",
        document_number = "900123456",
        verification_digit = verificationDigit,
        address = "Calle 10 # 20-30",
        city = "Bogotá",
        contact_email = "tesoreria@acme.co",
    };

    private static object Changes(bool isActive = true) => new
    {
        name = "Carlos Gómez",
        document_type = "cc",
        document_number = "79111222",
        address = "Carrera 7 # 45-10",
        city = "Medellín",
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
                "POST" => JsonContent.Create(NewClient()),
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

    [Theory]
    [MemberData(nameof(TenantRoles))]
    public async Task Create_AnyRoleOfTheTenant_Returns201WithSnakeCaseEnum(UserRole role)
    {
        var tenantId = Guid.CreateVersion7();
        var clientId = Guid.CreateVersion7();
        _factory.CreateClientHandler.Handle(Arg.Is<CreateClientCommand>(c => c.TenantId == tenantId), Arg.Any<CancellationToken>())
            .Returns(ResultDto<CreateClientResponseDto>.Success(new CreateClientResponseDto(clientId), Message.ClientCreated));

        var response = await MemberOf(tenantId, role).PostAsJsonAsync(Route(tenantId), NewClient());

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(Message.ClientCreated, body.GetProperty("message").GetString());
        Assert.Equal(clientId, body.GetProperty("results").GetProperty("client_id").GetGuid());
        await _factory.CreateClientHandler.Received(1).Handle(
            Arg.Is<CreateClientCommand>(c => c.TenantId == tenantId
                && c.Client.DocumentType == DocumentType.NIT
                && c.Client.DocumentNumber == "900123456"
                && c.Client.VerificationDigit == 8
                && c.Client.ContactEmail == "tesoreria@acme.co"),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Create_NitWithWrongVerificationDigit_Returns400OnVerificationDigit()
    {
        var tenantId = Guid.CreateVersion7();

        var response = await MemberOf(tenantId).PostAsJsonAsync(Route(tenantId), NewClient(verificationDigit: 3));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(ErrorCode.ValidationFailed, problem.GetProperty("code").GetString());
        Assert.Equal(Message.ClientVerificationDigitInvalid, problem.GetProperty("errors").GetProperty("verification_digit")[0].GetString());
        await _factory.CreateClientHandler.DidNotReceive().Handle(
            Arg.Is<CreateClientCommand>(c => c.TenantId == tenantId), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Create_NumericDocumentType_Returns400()
    {
        var tenantId = Guid.CreateVersion7();
        var body = new { name = "Acme", document_type = 1, document_number = "900123456", verification_digit = 8, address = "Calle 1", city = "Cali" };

        var response = await MemberOf(tenantId).PostAsJsonAsync(Route(tenantId), body);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Create_DocumentInUse_Returns409()
    {
        var tenantId = Guid.CreateVersion7();
        _factory.CreateClientHandler.Handle(Arg.Is<CreateClientCommand>(c => c.TenantId == tenantId), Arg.Any<CancellationToken>())
            .ThrowsAsync(new ConflictException(ErrorCode.ClientDocumentAlreadyRegistered, Message.ClientDocumentAlreadyRegistered));

        var response = await MemberOf(tenantId).PostAsJsonAsync(Route(tenantId), NewClient());

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal(ErrorCode.ClientDocumentAlreadyRegistered, (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("code").GetString());
    }

    [Fact]
    public async Task List_WithFilters_Returns200WithSnakeCaseItems()
    {
        var tenantId = Guid.CreateVersion7();
        var summary = new ClientSummaryDto
        {
            Id = Guid.CreateVersion7(),
            Name = "Acme S.A.S.",
            DocumentType = DocumentType.NIT,
            DocumentNumber = "900123456",
            VerificationDigit = 8,
            City = "Bogotá",
            ContactName = "Laura Pérez",
            IsActive = true,
            CreatedAt = new DateTimeOffset(2026, 12, 12, 10, 0, 0, TimeSpan.Zero),
        };
        _factory.ListClientsHandler.Handle(Arg.Is<ListClientsQuery>(q => q.TenantId == tenantId), Arg.Any<CancellationToken>())
            .Returns(ResultDto<PagedResultDto<ClientSummaryDto>>.Success(
                new PagedResultDto<ClientSummaryDto>([summary], 1, 20, 1, 1), Message.ClientsListed));

        var response = await MemberOf(tenantId).GetAsync($"{Route(tenantId)}?search=acme&is_active=true&sort_by=city&sort_order=desc");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var item = (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("results").GetProperty("items")[0];
        Assert.Equal("nit", item.GetProperty("document_type").GetString());
        Assert.Equal(8, item.GetProperty("verification_digit").GetInt32());
        Assert.Equal("Laura Pérez", item.GetProperty("contact_name").GetString());
        await _factory.ListClientsHandler.Received(1).Handle(
            Arg.Is<ListClientsQuery>(q => q.TenantId == tenantId
                && q.Filter.Search == "acme" && q.Filter.IsActive == true && q.Filter.SortBy == "city" && q.Filter.SortOrder == "desc"),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task List_UnknownSortBy_Returns400OnSortBy()
    {
        var tenantId = Guid.CreateVersion7();

        var response = await MemberOf(tenantId).GetAsync($"{Route(tenantId)}?sort_by=document_number");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(Message.ClientSortByInvalid, problem.GetProperty("errors").GetProperty("sort_by")[0].GetString());
    }

    [Fact]
    public async Task Get_ClientOfTheTenant_Returns200()
    {
        var tenantId = Guid.CreateVersion7();
        var clientId = Guid.CreateVersion7();
        var detail = new ClientDetailDto
        {
            Id = clientId,
            TenantId = tenantId,
            Name = "Carlos Gómez",
            DocumentType = DocumentType.CC,
            DocumentNumber = "79111222",
            Address = "Carrera 7 # 45-10",
            City = "Medellín",
            ContactEmail = "carlos@correo.co",
            IsActive = false,
            CreatedAt = new DateTimeOffset(2026, 12, 12, 10, 0, 0, TimeSpan.Zero),
        };
        _factory.GetClientHandler.Handle(Arg.Is<GetClientQuery>(q => q.TenantId == tenantId && q.ClientId == clientId), Arg.Any<CancellationToken>())
            .Returns(ResultDto<ClientDetailDto>.Success(detail, Message.ClientRetrieved));

        var response = await MemberOf(tenantId).GetAsync(Route(tenantId, clientId));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var results = (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("results");
        Assert.Equal("cc", results.GetProperty("document_type").GetString());
        Assert.Equal(JsonValueKind.Null, results.GetProperty("verification_digit").ValueKind);
        Assert.Equal("carlos@correo.co", results.GetProperty("contact_email").GetString());
        Assert.False(results.GetProperty("is_active").GetBoolean());
    }

    [Fact]
    public async Task Get_UnknownClient_Returns404()
    {
        var tenantId = Guid.CreateVersion7();
        var clientId = Guid.CreateVersion7();
        _factory.GetClientHandler.Handle(Arg.Is<GetClientQuery>(q => q.ClientId == clientId), Arg.Any<CancellationToken>())
            .ThrowsAsync(new NotFoundException(ErrorCode.ClientNotFound, Message.ClientNotFound));

        var response = await MemberOf(tenantId).GetAsync(Route(tenantId, clientId));

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal(ErrorCode.ClientNotFound, (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("code").GetString());
    }

    [Fact]
    public async Task Update_AsSupervisor_SendsTheChanges()
    {
        var tenantId = Guid.CreateVersion7();
        var clientId = Guid.CreateVersion7();
        _factory.UpdateClientHandler.Handle(Arg.Is<UpdateClientCommand>(c => c.ClientId == clientId), Arg.Any<CancellationToken>())
            .Returns(ResultDto<UpdateClientResponseDto>.Success(new UpdateClientResponseDto(clientId), Message.ClientUpdated));

        var response = await MemberOf(tenantId, UserRole.Supervisor).PutAsJsonAsync(Route(tenantId, clientId), Changes(isActive: true));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(clientId, (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("results").GetProperty("client_id").GetGuid());
        await _factory.UpdateClientHandler.Received(1).Handle(
            Arg.Is<UpdateClientCommand>(c => c.TenantId == tenantId
                && c.Client.IsActive && c.Client.DocumentType == DocumentType.CC && c.Client.VerificationDigit == null),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Update_CcWithVerificationDigit_Returns400OnVerificationDigit()
    {
        var tenantId = Guid.CreateVersion7();
        var body = new
        {
            name = "Carlos Gómez",
            document_type = "cc",
            document_number = "79111222",
            verification_digit = 1,
            address = "Carrera 7",
            city = "Medellín",
            is_active = true,
        };

        var response = await MemberOf(tenantId).PutAsJsonAsync(Route(tenantId, Guid.CreateVersion7()), body);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(Message.ClientVerificationDigitNotAllowed, problem.GetProperty("errors").GetProperty("verification_digit")[0].GetString());
    }

    [Fact]
    public async Task Delete_AsVendedor_Returns200()
    {
        var tenantId = Guid.CreateVersion7();
        var clientId = Guid.CreateVersion7();
        _factory.DeleteClientHandler.Handle(Arg.Is<DeleteClientCommand>(c => c.ClientId == clientId), Arg.Any<CancellationToken>())
            .Returns(ResultDto<DeleteClientResponseDto>.Success(new DeleteClientResponseDto(clientId), Message.ClientDeleted));

        var response = await MemberOf(tenantId).DeleteAsync(Route(tenantId, clientId));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(Message.ClientDeleted, (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("message").GetString());
        await _factory.DeleteClientHandler.Received(1).Handle(
            Arg.Is<DeleteClientCommand>(c => c.TenantId == tenantId && c.ClientId == clientId), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Delete_AlreadyInactive_Returns409()
    {
        var tenantId = Guid.CreateVersion7();
        var clientId = Guid.CreateVersion7();
        _factory.DeleteClientHandler.Handle(Arg.Is<DeleteClientCommand>(c => c.ClientId == clientId), Arg.Any<CancellationToken>())
            .ThrowsAsync(new ConflictException(ErrorCode.ClientAlreadyInactive, Message.ClientAlreadyInactive));

        var response = await MemberOf(tenantId).DeleteAsync(Route(tenantId, clientId));

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal(ErrorCode.ClientAlreadyInactive, (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("code").GetString());
    }
}
