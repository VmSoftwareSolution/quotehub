using QuoteHub.Domain.Enums;

namespace QuoteHub.Application.Features.Users.GetUser.Dtos;

public sealed record UserDetailDto
{
    public required Guid Id { get; init; }

    public required Guid TenantId { get; init; }

    public required string DocumentNumber { get; init; }

    public required string FullName { get; init; }

    public required string Email { get; init; }

    public required UserRole Role { get; init; }

    public required bool MustChangePassword { get; init; }

    public required bool IsActive { get; init; }

    public required DateTimeOffset CreatedAt { get; init; }
}
