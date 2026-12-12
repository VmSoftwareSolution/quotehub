using FluentValidation;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Validation;

public static class UserRules
{
    public const int MaxFullNameLength = 150;

    private const string _digitsOnly = "^[0-9]+$";

    public static IRuleBuilderOptions<T, string> ValidUserDocumentNumber<T>(this IRuleBuilderInitial<T, string> rule) =>
        rule.Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage(Message.UserDocumentNumberRequired)
            .Matches(_digitsOnly)
            .Length(IdentityDocumentLengths.MinCc, IdentityDocumentLengths.MaxCc).WithMessage(Message.CcLengthInvalid);

    public static IRuleBuilderOptions<T, string> ValidUserFullName<T>(this IRuleBuilderInitial<T, string> rule) =>
        rule.Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage(Message.UserFullNameRequired)
            .MaximumLength(MaxFullNameLength);
}
