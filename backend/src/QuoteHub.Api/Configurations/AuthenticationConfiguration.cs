using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using QuoteHub.Api.Policies;
using QuoteHub.Domain.Enums;
using QuoteHub.Infrastructure.Identity;

namespace QuoteHub.Api.Configurations;

public static class AuthenticationConfiguration
{
    public static IServiceCollection AddKeycloakAuthentication(this IServiceCollection services, IConfiguration configuration)
    {
        var keycloak = configuration.GetSection(KeycloakOptions.SectionName).Get<KeycloakOptions>()
            ?? throw new InvalidOperationException($"Section '{KeycloakOptions.SectionName}' is not configured.");

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.Authority = keycloak.Authority;
                options.Audience = keycloak.Audience;
                options.RequireHttpsMetadata = keycloak.RequireHttpsMetadata;
                options.MapInboundClaims = false;
                options.TokenValidationParameters.NameClaimType = "preferred_username";
                options.TokenValidationParameters.RoleClaimType = RealmRoles.ClaimType;
            });

        services.AddAuthorizationBuilder()
            .AddPolicy(AuthorizationPolicies.SuperAdmin, policy => policy.RequireRole(RealmRoles.SuperAdmin))
            .AddPolicy(AuthorizationPolicies.TenantAdmin, policy => policy
                .RequireAuthenticatedUser()
                .AddRequirements(new TenantRoleRequirement(new HashSet<UserRole> { UserRole.Admin })))
            .AddPolicy(AuthorizationPolicies.TenantMember, policy => policy
                .RequireAuthenticatedUser()
                .AddRequirements(new TenantRoleRequirement(new HashSet<UserRole> { UserRole.Admin, UserRole.Supervisor, UserRole.Vendedor })));
        services.AddScoped<IAuthorizationHandler, TenantRoleAuthorizationHandler>();

        return services;
    }
}
