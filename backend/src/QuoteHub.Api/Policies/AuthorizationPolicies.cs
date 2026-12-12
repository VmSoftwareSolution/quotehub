namespace QuoteHub.Api.Policies;

public static class AuthorizationPolicies
{
    public const string SuperAdmin = "SuperAdmin";

    public const string TenantAdmin = "TenantAdmin";

    public const string TenantMember = "TenantMember";
}
