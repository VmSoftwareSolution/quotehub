using QuoteHub.Domain.Entities;
using QuoteHub.Domain.Enums;

namespace QuoteHub.Application.Tests.Features.Users;

internal static class TenantUserEntities
{
    public static readonly DateTimeOffset CreatedAt = new(2026, 12, 1, 9, 0, 0, TimeSpan.Zero);

    public static readonly Guid TenantId = Guid.CreateVersion7(CreatedAt);

    public static TenantUserEntity Vendedor(string identityId) => new()
    {
        Id = Guid.CreateVersion7(CreatedAt),
        TenantId = TenantId,
        IdentityId = identityId,
        DocumentNumber = "1020304050",
        FullName = "Laura Díaz",
        Email = "laura@acme.co",
        Role = UserRole.Vendedor,
        MustChangePassword = false,
        IsActive = true,
        CreatedAt = CreatedAt,
    };
}
