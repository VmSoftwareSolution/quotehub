using QuoteHub.Application.Abstractions.Messaging;
using QuoteHub.Application.Common.Responses;
using QuoteHub.Application.Features.Workspaces.ListMyWorkspaces.Dtos;

namespace QuoteHub.Application.Features.Workspaces.ListMyWorkspaces.Queries;

public sealed record ListMyWorkspacesQuery(string IdentityId) : IRequest<ResultDto<IReadOnlyList<WorkspaceDto>>>;
