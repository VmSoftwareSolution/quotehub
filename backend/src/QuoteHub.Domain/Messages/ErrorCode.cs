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

    public const string BillingProfileTenantNotFound = "billing_profile.tenant_not_found";

    public const string ClientNotFound = "client.not_found";

    public const string ClientInactive = "client.inactive";

    public const string ClientAlreadyInactive = "client.already_inactive";

    public const string ClientDocumentAlreadyRegistered = "client.document_already_registered";

    public const string QuoteReasonInactive = "quote_reason.inactive";

    public const string QuoteNotFound = "quote.not_found";

    public const string QuoteBillingProfileMissing = "quote.billing_profile_missing";

    public const string QuoteNumberTaken = "quote.number_taken";

    public const string QuoteRequestAlreadyProcessed = "quote.request_already_processed";

    public const string QuoteConcurrencyConflict = "quote.concurrency_conflict";

    public const string QuoteNotEditable = "quote.not_editable";

    public const string QuoteTransitionNotAllowed = "quote.transition_not_allowed";

    public const string QuotePaymentNotAllowed = "quote.payment_not_allowed";

    public const string QuotePaymentExceedsBalance = "quote.payment_exceeds_balance";

    public const string QuotePreviewNotAllowed = "quote.preview_not_allowed";

    public const string QuoteDownloadNotAllowed = "quote.download_not_allowed";

    public const string QuoteApprovalRequired = "quote.approval_required";

    public const string QuoteReviewerRequired = "quote.reviewer_required";

    public const string QuotePaymentNotFound = "quote.payment_not_found";

    public const string QuotePaymentAttachmentNotFound = "quote.payment_attachment_not_found";
}
