using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using QuoteHub.Application.Common.Pagination;
using QuoteHub.Application.Common.Responses;
using QuoteHub.Application.Features.Users.CreateUser.Commands;
using QuoteHub.Application.Features.Users.CreateUser.Dtos;
using QuoteHub.Application.Features.Users.DeleteUser.Commands;
using QuoteHub.Application.Features.Users.DeleteUser.Dtos;
using QuoteHub.Application.Features.Users.GetUser.Dtos;
using QuoteHub.Application.Features.Users.GetUser.Queries;
using QuoteHub.Application.Features.Users.ListUsers.Dtos;
using QuoteHub.Application.Features.Users.ListUsers.Queries;
using QuoteHub.Application.Features.Users.UpdateUser.Commands;
using QuoteHub.Application.Features.Users.UpdateUser.Dtos;
using QuoteHub.Domain.Enums;
using QuoteHub.Domain.Exceptions;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Api.Tests.Controllers;

public class UsersControllerTests(QuoteHubApiFactory factory) : IClassFixture<QuoteHubApiFactory>
{
    private readonly QuoteHubApiFactory _factory = factory;

    private static string Route(Guid tenantId) => $"/api/tenants/{tenantId}/users";

    private static string Route(Guid tenantId, Guid userId) => $"{Route(tenantId)}/{userId}";

    private static object NewUser(string documentNumber = "1020304050") => new
    {
        document_number = documentNumber,
        full_name = "Laura Díaz",
        email = "laura@acme.co",
        role = "vendedor",
        temporary_password = "Temporal123*",
    };

    private static object Changes(bool isActive = true) => new
    {
        document_number = "1020304050",
        full_name = "Laura Díaz",
        role = "supervisor",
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

    private static HttpRequestMessage Request(string method, bool withUserId, Guid tenantId) =>
        new(new HttpMethod(method), withUserId ? Route(tenantId, Guid.CreateVersion7()) : Route(tenantId))
        {
            Content = method switch
            {
                "POST" => JsonContent.Create(NewUser()),
                "PUT" => JsonContent.Create(Changes()),
                _ => null,
            },
        };

    private HttpClient AdminOf(Guid tenantId, string subject)
    {
        _factory.TenantUserRepository.FindActiveRoleAsync(tenantId, subject, Arg.Any<CancellationToken>()).Returns(UserRole.Admin);
        return _factory.CreateClientFor(subject, "admin");
    }

    [Theory]
    [MemberData(nameof(Endpoints))]
    public async Task AnyEndpoint_WithoutToken_Returns401(string method, bool withUserId)
    {
        var response = await _factory.CreateClient().SendAsync(Request(method, withUserId, Guid.CreateVersion7()));

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Theory]
    [MemberData(nameof(Endpoints))]
    public async Task AnyEndpoint_AdminOfAnotherTenant_Returns403(string method, bool withUserId)
    {
        var subject = $"kc-{Guid.NewGuid()}";
        AdminOf(Guid.CreateVersion7(), subject);

        var response = await _factory.CreateClientFor(subject, "admin").SendAsync(Request(method, withUserId, Guid.CreateVersion7()));

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Theory]
    [InlineData(UserRole.Supervisor)]
    [InlineData(UserRole.Vendedor)]
    public async Task List_NonAdminMemberOfTheTenant_Returns403(UserRole role)
    {
        var tenantId = Guid.CreateVersion7();
        var subject = $"kc-{Guid.NewGuid()}";
        _factory.TenantUserRepository.FindActiveRoleAsync(tenantId, subject, Arg.Any<CancellationToken>()).Returns(role);

        var response = await _factory.CreateClientFor(subject, "admin").GetAsync(Route(tenantId));

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task List_SuperAdminWithoutMembership_Returns403()
    {
        var response = await _factory.CreateClientFor($"kc-{Guid.NewGuid()}", "super_admin").GetAsync(Route(Guid.CreateVersion7()));

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Create_AsTenantAdmin_Returns201ForThatTenant()
    {
        var tenantId = Guid.CreateVersion7();
        var userId = Guid.CreateVersion7();
        _factory.CreateUserHandler.Handle(Arg.Is<CreateUserCommand>(c => c.TenantId == tenantId), Arg.Any<CancellationToken>())
            .Returns(ResultDto<CreateUserResponseDto>.Success(new CreateUserResponseDto(userId, false), Message.UserCreated));

        var response = await AdminOf(tenantId, $"kc-{Guid.NewGuid()}").PostAsJsonAsync(Route(tenantId), NewUser());

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(Message.UserCreated, body.GetProperty("message").GetString());
        Assert.Equal(userId, body.GetProperty("results").GetProperty("user_id").GetGuid());
        Assert.False(body.GetProperty("results").GetProperty("has_existing_account").GetBoolean());
        await _factory.CreateUserHandler.Received(1).Handle(
            Arg.Is<CreateUserCommand>(c => c.TenantId == tenantId && c.User.Role == UserRole.Vendedor && c.User.Email == "laura@acme.co"),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Create_InvalidData_Returns400WithSnakeCaseFields()
    {
        var tenantId = Guid.CreateVersion7();

        var response = await AdminOf(tenantId, $"kc-{Guid.NewGuid()}").PostAsJsonAsync(Route(tenantId), NewUser(documentNumber: "12"));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(ErrorCode.ValidationFailed, problem.GetProperty("code").GetString());
        Assert.Equal(Message.CcLengthInvalid, problem.GetProperty("errors").GetProperty("document_number")[0].GetString());
    }

    [Fact]
    public async Task Create_PersonAlreadyInTenant_Returns409()
    {
        var tenantId = Guid.CreateVersion7();
        _factory.CreateUserHandler.Handle(Arg.Is<CreateUserCommand>(c => c.TenantId == tenantId), Arg.Any<CancellationToken>())
            .ThrowsAsync(new ConflictException(ErrorCode.UserAlreadyInTenant, Message.UserAlreadyInTenant));

        var response = await AdminOf(tenantId, $"kc-{Guid.NewGuid()}").PostAsJsonAsync(Route(tenantId), NewUser());

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(ErrorCode.UserAlreadyInTenant, problem.GetProperty("code").GetString());
    }

    [Fact]
    public async Task List_AsTenantAdmin_Returns200WithFilters()
    {
        var tenantId = Guid.CreateVersion7();
        var user = new UserSummaryDto
        {
            Id = Guid.CreateVersion7(),
            DocumentNumber = "1020304050",
            FullName = "Laura Díaz",
            Email = "laura@acme.co",
            Role = UserRole.Vendedor,
            MustChangePassword = true,
            IsActive = true,
            CreatedAt = new DateTimeOffset(2026, 12, 12, 10, 0, 0, TimeSpan.Zero),
        };
        _factory.ListUsersHandler.Handle(Arg.Is<ListUsersQuery>(q => q.TenantId == tenantId), Arg.Any<CancellationToken>())
            .Returns(ResultDto<PagedResultDto<UserSummaryDto>>.Success(
                new PagedResultDto<UserSummaryDto>([user], 1, 20, 1, 1), Message.UsersListed));

        var response = await AdminOf(tenantId, $"kc-{Guid.NewGuid()}")
            .GetAsync($"{Route(tenantId)}?search=laura&role=vendedor&is_active=true&sort_by=name&page_size=20");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var item = (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("results").GetProperty("items")[0];
        Assert.Equal("vendedor", item.GetProperty("role").GetString());
        Assert.True(item.GetProperty("must_change_password").GetBoolean());
        await _factory.ListUsersHandler.Received(1).Handle(
            Arg.Is<ListUsersQuery>(q => q.TenantId == tenantId
                && q.Filter.Search == "laura" && q.Filter.Role == "vendedor" && q.Filter.IsActive == true && q.Filter.SortBy == "name"),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Get_UnknownUser_Returns404()
    {
        var tenantId = Guid.CreateVersion7();
        var userId = Guid.CreateVersion7();
        _factory.GetUserHandler.Handle(Arg.Is<GetUserQuery>(q => q.UserId == userId), Arg.Any<CancellationToken>())
            .ThrowsAsync(new NotFoundException(ErrorCode.UserNotFound, Message.UserNotFound));

        var response = await AdminOf(tenantId, $"kc-{Guid.NewGuid()}").GetAsync(Route(tenantId, userId));

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal(ErrorCode.UserNotFound, (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("code").GetString());
    }

    [Fact]
    public async Task Get_AsTenantAdmin_Returns200()
    {
        var tenantId = Guid.CreateVersion7();
        var userId = Guid.CreateVersion7();
        var detail = new UserDetailDto
        {
            Id = userId,
            TenantId = tenantId,
            DocumentNumber = "1020304050",
            FullName = "Laura Díaz",
            Email = "laura@acme.co",
            Role = UserRole.Supervisor,
            MustChangePassword = false,
            IsActive = true,
            CreatedAt = new DateTimeOffset(2026, 12, 12, 10, 0, 0, TimeSpan.Zero),
        };
        _factory.GetUserHandler.Handle(Arg.Is<GetUserQuery>(q => q.TenantId == tenantId && q.UserId == userId), Arg.Any<CancellationToken>())
            .Returns(ResultDto<UserDetailDto>.Success(detail, Message.UserRetrieved));

        var response = await AdminOf(tenantId, $"kc-{Guid.NewGuid()}").GetAsync(Route(tenantId, userId));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var results = (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("results");
        Assert.Equal("supervisor", results.GetProperty("role").GetString());
        Assert.Equal("1020304050", results.GetProperty("document_number").GetString());
    }

    [Fact]
    public async Task Update_AsTenantAdmin_SendsTheActorIdentity()
    {
        var tenantId = Guid.CreateVersion7();
        var userId = Guid.CreateVersion7();
        var subject = $"kc-{Guid.NewGuid()}";
        _factory.UpdateUserHandler.Handle(Arg.Is<UpdateUserCommand>(c => c.UserId == userId), Arg.Any<CancellationToken>())
            .Returns(ResultDto<UpdateUserResponseDto>.Success(new UpdateUserResponseDto(userId), Message.UserUpdated));

        var response = await AdminOf(tenantId, subject).PutAsJsonAsync(Route(tenantId, userId), Changes(isActive: false));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        await _factory.UpdateUserHandler.Received(1).Handle(
            Arg.Is<UpdateUserCommand>(c =>
                c.TenantId == tenantId && c.ActorIdentityId == subject && c.User.Role == UserRole.Supervisor && !c.User.IsActive),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Update_OwnAccess_Returns409()
    {
        var tenantId = Guid.CreateVersion7();
        var userId = Guid.CreateVersion7();
        _factory.UpdateUserHandler.Handle(Arg.Is<UpdateUserCommand>(c => c.UserId == userId), Arg.Any<CancellationToken>())
            .ThrowsAsync(new ConflictException(ErrorCode.UserCannotChangeOwnAccess, Message.UserCannotChangeOwnAccess));

        var response = await AdminOf(tenantId, $"kc-{Guid.NewGuid()}").PutAsJsonAsync(Route(tenantId, userId), Changes());

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal(
            ErrorCode.UserCannotChangeOwnAccess,
            (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("code").GetString());
    }

    [Fact]
    public async Task Delete_AsTenantAdmin_SendsTheActorIdentity()
    {
        var tenantId = Guid.CreateVersion7();
        var userId = Guid.CreateVersion7();
        var subject = $"kc-{Guid.NewGuid()}";
        _factory.DeleteUserHandler.Handle(Arg.Is<DeleteUserCommand>(c => c.UserId == userId), Arg.Any<CancellationToken>())
            .Returns(ResultDto<DeleteUserResponseDto>.Success(new DeleteUserResponseDto(userId), Message.UserDeleted));

        var response = await AdminOf(tenantId, subject).DeleteAsync(Route(tenantId, userId));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(Message.UserDeleted, (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("message").GetString());
        await _factory.DeleteUserHandler.Received(1).Handle(
            Arg.Is<DeleteUserCommand>(c => c.TenantId == tenantId && c.ActorIdentityId == subject),
            Arg.Any<CancellationToken>());
    }
}
