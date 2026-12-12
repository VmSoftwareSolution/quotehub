using FluentValidation;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Validation;

public static class QuoteReasonRules
{
    public const int MaxNameLength = 100;

    public const int MaxDescriptionLength = 500;

    private const string _twoLetters = @"^\s*[A-Za-z]{2}\s*$";

    public static IRuleBuilderOptions<T, string> ValidQuoteReasonName<T>(this IRuleBuilderInitial<T, string> rule) =>
        rule.Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage(Message.QuoteReasonNameRequired)
            .MaximumLength(MaxNameLength);

    public static IRuleBuilderOptions<T, string> ValidQuoteReasonAbbreviation<T>(this IRuleBuilderInitial<T, string> rule) =>
        rule.Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage(Message.QuoteReasonAbbreviationRequired)
            .Matches(_twoLetters).WithMessage(Message.QuoteReasonAbbreviationInvalid);

    public static IRuleBuilderOptions<T, string> ValidQuoteReasonDescription<T>(this IRuleBuilderInitial<T, string> rule) =>
        rule.Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage(Message.QuoteReasonDescriptionRequired)
            .MaximumLength(MaxDescriptionLength);
}
