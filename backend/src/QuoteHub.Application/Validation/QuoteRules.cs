using FluentValidation;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Validation;

public static class QuoteRules
{
    public const int MaxDescriptionLength = 2000;

    public const int MaxNoteLength = 500;

    private const int _maxCityLength = 100;
    private const int _maxContractReferenceLength = 50;
    private const int _amountPrecision = 14;
    private const int _amountScale = 2;

    public static IRuleBuilderOptions<T, Guid> ValidReference<T>(this IRuleBuilderInitial<T, Guid> rule) => rule.NotEmpty();

    public static IRuleBuilderOptions<T, string> ValidIssueCity<T>(this IRuleBuilderInitial<T, string> rule) =>
        rule.Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage(Message.QuoteIssueCityRequired)
            .MaximumLength(_maxCityLength);

    public static IRuleBuilderOptions<T, DateOnly> ValidIssueDate<T>(this IRuleBuilderInitial<T, DateOnly> rule) =>
        rule.NotEmpty().WithMessage(Message.QuoteIssueDateRequired);

    public static IRuleBuilderOptions<T, decimal> ValidQuoteAmount<T>(this IRuleBuilderInitial<T, decimal> rule, string message) =>
        rule.Cascade(CascadeMode.Stop)
            .GreaterThan(0).WithMessage(message)
            .PrecisionScale(_amountPrecision, _amountScale, true).WithMessage(message);

    public static IRuleBuilderOptions<T, string> ValidQuoteDescription<T>(this IRuleBuilderInitial<T, string> rule) =>
        rule.Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage(Message.QuoteDescriptionRequired)
            .MaximumLength(MaxDescriptionLength);

    public static IRuleBuilderOptions<T, DateOnly?> ValidPeriodEnd<T>(
        this IRuleBuilderInitial<T, DateOnly?> rule, Func<T, DateOnly?> periodStart) =>
        rule.Cascade(CascadeMode.Stop)
            .Must((root, end) => periodStart(root).HasValue == end.HasValue).WithMessage(Message.QuotePeriodIncomplete)
            .Must((root, end) => end is null || periodStart(root) is not { } start || end >= start).WithMessage(Message.QuotePeriodInvalid);

    public static IRuleBuilderOptions<T, string?> ValidContractReference<T>(this IRuleBuilderInitial<T, string?> rule) =>
        rule.MaximumLength(_maxContractReferenceLength);

    public static IRuleBuilderOptions<T, string?> ValidNote<T>(this IRuleBuilderInitial<T, string?> rule) =>
        rule.MaximumLength(MaxNoteLength);

    public static IRuleBuilderOptions<T, int> ValidVersion<T>(this IRuleBuilderInitial<T, int> rule) =>
        rule.GreaterThan(0).WithMessage(Message.QuoteVersionRequired);
}
