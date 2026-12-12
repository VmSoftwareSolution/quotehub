using QuoteHub.Domain.Enums;

namespace QuoteHub.Application.Validation;

public static class QuoteStatusFlow
{
    private static readonly Dictionary<QuoteStatus, QuoteStatus[]> _manualTargets = new()
    {
        [QuoteStatus.Created] = [QuoteStatus.InReview, QuoteStatus.Cancelled],
        [QuoteStatus.InReview] = [QuoteStatus.Created, QuoteStatus.Cancelled],
        [QuoteStatus.Approved] = [QuoteStatus.Cancelled],
        [QuoteStatus.Downloaded] = [QuoteStatus.Sent, QuoteStatus.Cancelled],
        [QuoteStatus.Sent] = [QuoteStatus.PendingPayment, QuoteStatus.Cancelled],
        [QuoteStatus.PendingPayment] = [QuoteStatus.Cancelled],
    };

    public static bool IsReviewer(bool tenantRequiresApproval, UserRole role) =>
        !tenantRequiresApproval || role is UserRole.Admin or UserRole.Supervisor;

    public static IReadOnlyList<QuoteStatus> ManualTargets(QuoteStatus from) =>
        _manualTargets.TryGetValue(from, out var targets) ? targets : [];

    public static IReadOnlyList<QuoteStatus> ManualTargets(QuoteStatus from, bool isReviewer) =>
        ManualTargets(from).Where(to => isReviewer || !RequiresReviewer(from, to)).ToList();

    public static bool CanTransition(QuoteStatus from, QuoteStatus to) => ManualTargets(from).Contains(to);

    public static bool RequiresReviewer(QuoteStatus from, QuoteStatus to) => from == QuoteStatus.InReview && to == QuoteStatus.Created;

    public static bool IsEditableStatus(QuoteStatus status) => status is QuoteStatus.Created or QuoteStatus.InReview;

    public static bool CanEdit(QuoteStatus status, bool isReviewer) =>
        status == QuoteStatus.Created || (status == QuoteStatus.InReview && isReviewer);

    public static bool CanPreview(QuoteStatus status) => IsEditableStatus(status);

    public static bool CanApprove(QuoteStatus status, bool isReviewer) => status == QuoteStatus.InReview && isReviewer;

    public static bool IsFrozen(QuoteStatus status) =>
        status is QuoteStatus.Approved or QuoteStatus.Downloaded or QuoteStatus.Sent or QuoteStatus.PendingPayment
            or QuoteStatus.PartiallyPaid or QuoteStatus.Paid;

    public static bool AcceptsPayments(QuoteStatus status) =>
        status is QuoteStatus.Downloaded or QuoteStatus.Sent or QuoteStatus.PendingPayment or QuoteStatus.PartiallyPaid;

    public static QuoteStatus StatusAfterPayments(decimal amount, decimal paidAmount) =>
        paidAmount >= amount ? QuoteStatus.Paid : QuoteStatus.PartiallyPaid;
}
