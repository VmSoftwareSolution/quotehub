namespace QuoteHub.Domain.Messages;

public static class ErrorCode
{
    public const string ValidationFailed = "validation_failed";

    public const string TenantDocumentAlreadyRegistered = "tenant.document_already_registered";

    public const string TenantNotFound = "tenant.not_found";

    public const string TenantAlreadyInactive = "tenant.already_inactive";

    public const string UserEmailAlreadyRegistered = "user.email_already_registered";

    public const string UserAlreadyInTenant = "user.already_in_tenant";

    public const string UserInactiveInTenant = "user.inactive_in_tenant";

    public const string UserNotFound = "user.not_found";

    public const string UserAlreadyInactive = "user.already_inactive";

    public const string UserCannotChangeOwnAccess = "user.cannot_change_own_access";

    public const string QuoteReasonNotFound = "quote_reason.not_found";

    public const string QuoteReasonAlreadyInactive = "quote_reason.already_inactive";

    public const string QuoteReasonNameAlreadyRegistered = "quote_reason.name_already_registered";

    public const string QuoteReasonAbbreviationAlreadyRegistered = "quote_reason.abbreviation_already_registered";
}
