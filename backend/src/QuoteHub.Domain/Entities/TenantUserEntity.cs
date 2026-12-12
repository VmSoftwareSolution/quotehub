using QuoteHub.Domain.Enums;

namespace QuoteHub.Domain.Entities;

public sealed class TenantUserEntity
{
    public required Guid Id { get; set; }

    public required Guid TenantId { get; set; }

    public required string IdentityId { get; set; }

    public required string DocumentNumber { get; set; }

    public required string FullName { get; set; }

    public required string Email { get; set; }

    public required UserRole Role { get; set; }

    public required bool MustChangePassword { get; set; }

    public required bool IsActive { get; set; }

    public required DateTimeOffset CreatedAt { get; set; }
}
