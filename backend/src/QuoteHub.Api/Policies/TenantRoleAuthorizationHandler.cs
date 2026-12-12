using Microsoft.AspNetCore.Authorization;
using QuoteHub.Api.Extensions;
using QuoteHub.Application.Interfaces;

namespace QuoteHub.Api.Policies;

public sealed class TenantRoleAuthorizationHandler(ITenantUserRepository userRepository) : AuthorizationHandler<TenantRoleRequirement>
{
    private readonly ITenantUserRepository _userRepository = userRepository;

    protected override async Task HandleRequirementAsync(AuthorizationHandlerContext context, TenantRoleRequirement requirement)
    {
        if (context.User.Identity?.IsAuthenticated != true
            || context.Resource is not HttpContext httpContext
            || !TryGetTenantId(httpContext, out var tenantId))
        {
            return;
        }

        var role = await _userRepository.FindActiveRoleAsync(tenantId, context.User.GetIdentityId(), httpContext.RequestAborted);

        if (role is { } activeRole && requirement.AllowedRoles.Contains(activeRole))
        {
            context.Succeed(requirement);
        }
    }

    private static bool TryGetTenantId(HttpContext httpContext, out Guid tenantId) =>
        Guid.TryParse(httpContext.GetRouteValue(TenantRoleRequirement.TenantIdRouteKey)?.ToString(), out tenantId);
}
