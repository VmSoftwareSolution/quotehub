using NSubstitute;
using QuoteHub.Application.Features.Workspaces.ListMyWorkspaces.Queries;
using QuoteHub.Application.Interfaces;
using QuoteHub.Domain.Enums;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Tests.Features.Workspaces.ListMyWorkspaces;

public class ListMyWorkspacesQueryHandlerTests
{
    private const string IdentityId = "6b0f8a52-3c1e-4c7a-9d3e-2f1a0b9c8d7e";

    private readonly ITenantUserRepository _userRepository = Substitute.For<ITenantUserRepository>();
    private readonly ListMyWorkspacesQueryHandler _handler;

    public ListMyWorkspacesQueryHandlerTests()
    {
        _handler = new ListMyWorkspacesQueryHandler(_userRepository);
    }

    [Fact]
    public async Task Handle_UserInSeveralTenants_ReturnsEachWorkspaceWithItsRole()
    {
        var acme = new WorkspaceMembership(Guid.CreateVersion7(), "Acme", "Acme S.A.S.", UserRole.Admin);
        var globex = new WorkspaceMembership(Guid.CreateVersion7(), "Globex", null, UserRole.Vendedor);
        _userRepository.ListActiveWorkspacesAsync(IdentityId, Arg.Any<CancellationToken>()).Returns([acme, globex]);

        var result = await _handler.Handle(new ListMyWorkspacesQuery(IdentityId), CancellationToken.None);

        Assert.Equal(Message.WorkspacesListed, result.Message);
        Assert.Collection(
            result.Results,
            workspace =>
            {
                Assert.Equal(acme.TenantId, workspace.TenantId);
                Assert.Equal("Acme", workspace.DisplayName);
                Assert.Equal("Acme S.A.S.", workspace.LegalName);
                Assert.Equal(UserRole.Admin, workspace.Role);
            },
            workspace =>
            {
                Assert.Equal(globex.TenantId, workspace.TenantId);
                Assert.Null(workspace.LegalName);
                Assert.Equal(UserRole.Vendedor, workspace.Role);
            });
    }

    [Fact]
    public async Task Handle_UserWithoutEnabledTenants_ReturnsEmptyList()
    {
        _userRepository.ListActiveWorkspacesAsync(IdentityId, Arg.Any<CancellationToken>()).Returns([]);

        var result = await _handler.Handle(new ListMyWorkspacesQuery(IdentityId), CancellationToken.None);

        Assert.Empty(result.Results);
    }
}
