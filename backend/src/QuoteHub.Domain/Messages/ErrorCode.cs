namespace QuoteHub.Domain.Messages;

public static class ErrorCode
{
    public const string ValidationFailed = "validation_failed";

    public const string TenantDocumentAlreadyRegistered = "tenant.document_already_registered";

    public const string TenantNotFound = "tenant.not_found";

    public const string TenantAlreadyInactive = "tenant.already_inactive";

    public const string UserEmailAlreadyRegistered = "user.email_already_registered";

    public const string UserAlreadyInTenant = "user.already_in_tenant";
}
