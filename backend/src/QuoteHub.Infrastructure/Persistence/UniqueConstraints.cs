namespace QuoteHub.Infrastructure.Persistence;

public static class UniqueConstraints
{
    public const string TenantDocument = "ux_tenants_document";

    public const string UserTenantEmail = "ux_users_tenant_email";

    public const string UserTenantIdentity = "ux_users_tenant_keycloak_user_id";

    public const string QuoteReasonTenantAbbreviation = "ux_quote_reasons_tenant_abbreviation";

    public const string QuoteReasonTenantName = "ux_quote_reasons_tenant_name";
}
