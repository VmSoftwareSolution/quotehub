using QuoteHub.Domain.Enums;

namespace QuoteHub.Application.Features.Workspaces.ListMyWorkspaces.Dtos;

public sealed record WorkspaceDto
{
    public required Guid TenantId { get; init; }

    public required string DisplayName { get; init; }

    public string? LegalName { get; init; }

    public required UserRole Role { get; init; }
}
