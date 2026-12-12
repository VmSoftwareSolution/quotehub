using QuoteHub.Application.Common.Responses;
using QuoteHub.Application.Features.Workspaces.ListMyWorkspaces.Dtos;
using QuoteHub.Application.Interfaces;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Features.Workspaces.ListMyWorkspaces.Mappers;

public static class ListMyWorkspacesMapper
{
    public static ResultDto<IReadOnlyList<WorkspaceDto>> ToResult(this IReadOnlyList<WorkspaceMembership> memberships) =>
        ResultDto<IReadOnlyList<WorkspaceDto>>.Success(memberships.Select(ToWorkspace).ToList(), Message.WorkspacesListed);

    private static WorkspaceDto ToWorkspace(WorkspaceMembership membership) => new()
    {
        TenantId = membership.TenantId,
        DisplayName = membership.DisplayName,
        LegalName = membership.LegalName,
        Role = membership.Role,
    };
}
