using QuoteHub.Domain.Enums;

namespace QuoteHub.Application.Interfaces;

public sealed record NewIdentityUser
{
    public required Guid TenantId { get; init; }

    public required string Email { get; init; }

    public required string FullName { get; init; }

    public required string TemporaryPassword { get; init; }

    public required UserRole Role { get; init; }
}
