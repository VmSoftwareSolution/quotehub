using Microsoft.AspNetCore.Authorization;
using QuoteHub.Domain.Enums;

namespace QuoteHub.Api.Policies;

public sealed record TenantRoleRequirement(IReadOnlySet<UserRole> AllowedRoles) : IAuthorizationRequirement
{
    public const string TenantIdRouteKey = "tenantId";
}
