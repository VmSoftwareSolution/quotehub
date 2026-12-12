using Microsoft.AspNetCore.Authorization;
using QuoteHub.Domain.Enums;

namespace QuoteHub.Api.Policies;

public sealed record TenantRoleRequirement(UserRole Role) : IAuthorizationRequirement
{
    public const string TenantIdRouteKey = "tenantId";
}
