using QuoteHub.Application.Abstractions.Messaging;
using QuoteHub.Application.Common.Responses;
using QuoteHub.Application.Features.Workspaces.ListMyWorkspaces.Dtos;
using QuoteHub.Application.Features.Workspaces.ListMyWorkspaces.Mappers;
using QuoteHub.Application.Interfaces;

namespace QuoteHub.Application.Features.Workspaces.ListMyWorkspaces.Queries;

public sealed class ListMyWorkspacesQueryHandler(ITenantUserRepository userRepository)
    : IRequestHandler<ListMyWorkspacesQuery, ResultDto<IReadOnlyList<WorkspaceDto>>>
{
    private readonly ITenantUserRepository _userRepository = userRepository;

    public async Task<ResultDto<IReadOnlyList<WorkspaceDto>>> Handle(ListMyWorkspacesQuery request, CancellationToken cancellationToken)
    {
        var memberships = await _userRepository.ListActiveWorkspacesAsync(request.IdentityId, cancellationToken);

        return memberships.ToResult();
    }
}
