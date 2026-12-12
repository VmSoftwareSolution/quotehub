using QuoteHub.Application.Validation;
using QuoteHub.Domain.Enums;

namespace QuoteHub.Application.Tests.Validation;

public class QuoteStatusFlowTests
{
    public static TheoryData<QuoteStatus, QuoteStatus> AllowedTransitions() => new()
    {
        { QuoteStatus.Created, QuoteStatus.InReview },
        { QuoteStatus.Created, QuoteStatus.Cancelled },
        { QuoteStatus.InReview, QuoteStatus.Created },
        { QuoteStatus.InReview, QuoteStatus.Cancelled },
        { QuoteStatus.Approved, QuoteStatus.Cancelled },
        { QuoteStatus.Downloaded, QuoteStatus.Sent },
        { QuoteStatus.Downloaded, QuoteStatus.Cancelled },
        { QuoteStatus.Sent, QuoteStatus.PendingPayment },
        { QuoteStatus.Sent, QuoteStatus.Cancelled },
        { QuoteStatus.PendingPayment, QuoteStatus.Cancelled },
    };

    public static TheoryData<QuoteStatus, QuoteStatus> EveryOtherTransition()
    {
        var allowed = AllowedTransitions().Select(row => ((QuoteStatus)row[0], (QuoteStatus)row[1])).ToHashSet();
        var data = new TheoryData<QuoteStatus, QuoteStatus>();
        foreach (var from in Enum.GetValues<QuoteStatus>())
        {
            foreach (var to in Enum.GetValues<QuoteStatus>().Where(to => !allowed.Contains((from, to))))
            {
                data.Add(from, to);
            }
        }

        return data;
    }

    [Theory]
    [MemberData(nameof(AllowedTransitions))]
    public void CanTransition_AllowedManualChange_IsTrue(QuoteStatus from, QuoteStatus to)
    {
        Assert.True(QuoteStatusFlow.CanTransition(from, to));
    }

    [Theory]
    [MemberData(nameof(EveryOtherTransition))]
    public void CanTransition_AnyOtherChange_IsFalse(QuoteStatus from, QuoteStatus to)
    {
        Assert.False(QuoteStatusFlow.CanTransition(from, to));
    }

    [Theory]
    [InlineData(QuoteStatus.Paid)]
    [InlineData(QuoteStatus.Cancelled)]
    [InlineData(QuoteStatus.PartiallyPaid)]
    public void ManualTargets_FinalOrPaymentDrivenStatus_IsEmpty(QuoteStatus status)
    {
        Assert.Empty(QuoteStatusFlow.ManualTargets(status));
    }

    [Fact]
    public void ManualTargets_SellerInReview_CannotReturnToCreated()
    {
        Assert.Equal([QuoteStatus.Cancelled], QuoteStatusFlow.ManualTargets(QuoteStatus.InReview, isReviewer: false));
        Assert.Equal([QuoteStatus.Created, QuoteStatus.Cancelled], QuoteStatusFlow.ManualTargets(QuoteStatus.InReview, isReviewer: true));
    }

    [Theory]
    [InlineData(false, UserRole.Vendedor, true)]
    [InlineData(true, UserRole.Vendedor, false)]
    [InlineData(true, UserRole.Supervisor, true)]
    [InlineData(true, UserRole.Admin, true)]
    public void IsReviewer_DependsOnTenantRuleAndRole(bool requiresApproval, UserRole role, bool expected)
    {
        Assert.Equal(expected, QuoteStatusFlow.IsReviewer(requiresApproval, role));
    }

    [Theory]
    [InlineData(QuoteStatus.Created, false, true)]
    [InlineData(QuoteStatus.Created, true, true)]
    [InlineData(QuoteStatus.InReview, false, false)]
    [InlineData(QuoteStatus.InReview, true, true)]
    [InlineData(QuoteStatus.Approved, true, false)]
    [InlineData(QuoteStatus.Paid, true, false)]
    public void CanEdit_SellerOnlyWhileCreatedAndReviewerWhileInReview(QuoteStatus status, bool isReviewer, bool expected)
    {
        Assert.Equal(expected, QuoteStatusFlow.CanEdit(status, isReviewer));
    }

    [Theory]
    [InlineData(QuoteStatus.Created, true)]
    [InlineData(QuoteStatus.InReview, true)]
    [InlineData(QuoteStatus.Approved, false)]
    [InlineData(QuoteStatus.Downloaded, false)]
    [InlineData(QuoteStatus.Cancelled, false)]
    public void CanPreview_OnlyBeforeApproval(QuoteStatus status, bool expected)
    {
        Assert.Equal(expected, QuoteStatusFlow.CanPreview(status));
    }

    [Theory]
    [InlineData(QuoteStatus.InReview, true, true)]
    [InlineData(QuoteStatus.InReview, false, false)]
    [InlineData(QuoteStatus.Created, true, false)]
    [InlineData(QuoteStatus.Approved, true, false)]
    public void CanApprove_OnlyReviewerOnQuoteInReview(QuoteStatus status, bool isReviewer, bool expected)
    {
        Assert.Equal(expected, QuoteStatusFlow.CanApprove(status, isReviewer));
    }

    [Theory]
    [InlineData(QuoteStatus.Approved, true)]
    [InlineData(QuoteStatus.Downloaded, true)]
    [InlineData(QuoteStatus.Sent, true)]
    [InlineData(QuoteStatus.PendingPayment, true)]
    [InlineData(QuoteStatus.PartiallyPaid, true)]
    [InlineData(QuoteStatus.Paid, true)]
    [InlineData(QuoteStatus.Created, false)]
    [InlineData(QuoteStatus.InReview, false)]
    [InlineData(QuoteStatus.Cancelled, false)]
    public void IsFrozen_FromApprovalUntilPaid(QuoteStatus status, bool expected)
    {
        Assert.Equal(expected, QuoteStatusFlow.IsFrozen(status));
    }

    [Theory]
    [InlineData(QuoteStatus.Downloaded, true)]
    [InlineData(QuoteStatus.Sent, true)]
    [InlineData(QuoteStatus.PendingPayment, true)]
    [InlineData(QuoteStatus.PartiallyPaid, true)]
    [InlineData(QuoteStatus.Created, false)]
    [InlineData(QuoteStatus.InReview, false)]
    [InlineData(QuoteStatus.Approved, false)]
    [InlineData(QuoteStatus.Paid, false)]
    [InlineData(QuoteStatus.Cancelled, false)]
    public void AcceptsPayments_OnlyOnceDownloaded(QuoteStatus status, bool expected)
    {
        Assert.Equal(expected, QuoteStatusFlow.AcceptsPayments(status));
    }

    [Theory]
    [InlineData(100, 40, QuoteStatus.PartiallyPaid)]
    [InlineData(100, 100, QuoteStatus.Paid)]
    public void StatusAfterPayments_ComparesPaidWithAmount(decimal amount, decimal paid, QuoteStatus expected)
    {
        Assert.Equal(expected, QuoteStatusFlow.StatusAfterPayments(amount, paid));
    }
}
