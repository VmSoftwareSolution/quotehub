using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using NSubstitute;
using QuoteHub.Application.Common.Responses;
using QuoteHub.Application.Features.Users.RegisterSignIn.Commands;
using QuoteHub.Application.Features.Users.RegisterSignIn.Dtos;
using QuoteHub.Application.Features.Workspaces.ListMyWorkspaces.Dtos;
using QuoteHub.Application.Features.Workspaces.ListMyWorkspaces.Queries;
using QuoteHub.Domain.Enums;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Api.Tests.Controllers;

public class MeControllerTests(QuoteHubApiFactory factory) : IClassFixture<QuoteHubApiFactory>
{
    private const string WorkspacesRoute = "/api/me/workspaces";
    private const string SignInsRoute = "/api/me/sign-ins";

    private readonly QuoteHubApiFactory _factory = factory;

    [Fact]
    public async Task GetWorkspaces_WithoutToken_Returns401()
    {
        var response = await _factory.CreateClient().GetAsync(WorkspacesRoute);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Theory]
    [InlineData("admin")]
    [InlineData("vendedor")]
    [InlineData("admin,supervisor")]
    public async Task GetWorkspaces_AnyAuthenticatedUser_ListsTheWorkspacesOfItsOwnAccount(string roles)
    {
        var subject = $"kc-{Guid.NewGuid()}";
        var tenantId = Guid.CreateVersion7();
        IReadOnlyList<WorkspaceDto> workspaces =
            [new WorkspaceDto { TenantId = tenantId, DisplayName = "Acme", LegalName = "Acme S.A.S.", Role = UserRole.Admin }];
        _factory.ListMyWorkspacesHandler
            .Handle(Arg.Is<ListMyWorkspacesQuery>(q => q.IdentityId == subject), Arg.Any<CancellationToken>())
            .Returns(ResultDto<IReadOnlyList<WorkspaceDto>>.Success(workspaces, Message.WorkspacesListed));

        var response = await _factory.CreateClientFor(subject, roles).GetAsync(WorkspacesRoute);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(Message.WorkspacesListed, body.GetProperty("message").GetString());
        var workspace = body.GetProperty("results")[0];
        Assert.Equal(tenantId, workspace.GetProperty("tenant_id").GetGuid());
        Assert.Equal("Acme", workspace.GetProperty("display_name").GetString());
        Assert.Equal("Acme S.A.S.", workspace.GetProperty("legal_name").GetString());
        Assert.Equal("admin", workspace.GetProperty("role").GetString());
    }

    [Fact]
    public async Task PostSignIn_WithoutToken_Returns401()
    {
        var response = await _factory.CreateClient().PostAsync(SignInsRoute, null);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task PostSignIn_Authenticated_RegistersTheSignInOfItsOwnAccount()
    {
        var subject = $"kc-{Guid.NewGuid()}";
        _factory.RegisterSignInHandler
            .Handle(Arg.Is<RegisterSignInCommand>(c => c.IdentityId == subject), Arg.Any<CancellationToken>())
            .Returns(ResultDto<RegisterSignInResponseDto>.Success(new RegisterSignInResponseDto(true), Message.SignInRegistered));

        var response = await _factory.CreateClientFor(subject, "admin").PostAsync(SignInsRoute, null);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(Message.SignInRegistered, body.GetProperty("message").GetString());
        Assert.True(body.GetProperty("results").GetProperty("password_change_registered").GetBoolean());
    }
}
