using FluentValidation;
using QuoteHub.Domain.Enums;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Validation;

public static class ClientRules
{
    public const int MaxNameLength = 200;

    public const int MaxCityLength = 100;

    private const int _maxAddressLength = 200;
    private const int _maxContactNameLength = 150;
    private const int _maxEmailLength = 254;
    private const int _maxPhoneLength = 30;
    private const int _maxDocumentLength = 15;
    private const string _optionalEmail = @"^\s*$|^\s*[^@\s]+@[^@\s]+\s*$";

    public static IRuleBuilderOptions<T, string> ValidClientName<T>(this IRuleBuilderInitial<T, string> rule) =>
        rule.Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage(Message.ClientNameRequired)
            .MaximumLength(MaxNameLength);

    public static IRuleBuilderOptions<T, string> ValidClientDocumentNumber<T>(
        this IRuleBuilderInitial<T, string> rule, Func<T, DocumentType> documentType) =>
        rule.Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage(Message.ClientDocumentNumberRequired)
            .Must(IsDigits).WithMessage(Message.ClientDocumentNumberInvalid)
            .Must((root, number) => documentType(root) != DocumentType.NIT || number.Length == IdentityDocumentLengths.Nit)
            .WithMessage(Message.ClientNitLengthInvalid)
            .Must((root, number) => documentType(root) != DocumentType.CC || IsCcLength(number))
            .WithMessage(Message.CcLengthInvalid);

    public static IRuleBuilderOptions<T, int?> ValidClientVerificationDigit<T>(
        this IRuleBuilderInitial<T, int?> rule, Func<T, DocumentType> documentType, Func<T, string> documentNumber) =>
        rule.Cascade(CascadeMode.Stop)
            .Must((root, digit) => documentType(root) != DocumentType.CC || digit is null)
            .WithMessage(Message.ClientVerificationDigitNotAllowed)
            .Must((root, digit) => documentType(root) != DocumentType.NIT || digit is not null)
            .WithMessage(Message.ClientVerificationDigitRequired)
            .Must((root, digit) => !IsCompleteNit(documentType(root), documentNumber(root)) || NitVerificationDigit.Calculate(documentNumber(root)) == digit)
            .WithMessage(Message.ClientVerificationDigitInvalid);

    public static IRuleBuilderOptions<T, string> ValidClientAddress<T>(this IRuleBuilderInitial<T, string> rule) =>
        rule.Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage(Message.ClientAddressRequired)
            .MaximumLength(_maxAddressLength);

    public static IRuleBuilderOptions<T, string> ValidClientCity<T>(this IRuleBuilderInitial<T, string> rule) =>
        rule.Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage(Message.ClientCityRequired)
            .MaximumLength(MaxCityLength);

    public static IRuleBuilderOptions<T, string?> ValidClientContactName<T>(this IRuleBuilderInitial<T, string?> rule) =>
        rule.MaximumLength(_maxContactNameLength);

    public static IRuleBuilderOptions<T, string?> ValidClientContactEmail<T>(this IRuleBuilderInitial<T, string?> rule) =>
        rule.Cascade(CascadeMode.Stop)
            .Matches(_optionalEmail)
            .MaximumLength(_maxEmailLength);

    public static IRuleBuilderOptions<T, string?> ValidClientContactPhone<T>(this IRuleBuilderInitial<T, string?> rule) =>
        rule.MaximumLength(_maxPhoneLength);

    private static bool IsDigits(string value) => value.Length <= _maxDocumentLength && value.All(char.IsAsciiDigit);

    private static bool IsCcLength(string value) =>
        value.Length is >= IdentityDocumentLengths.MinCc and <= IdentityDocumentLengths.MaxCc;

    private static bool IsCompleteNit(DocumentType documentType, string? number) =>
        documentType == DocumentType.NIT && number is { Length: IdentityDocumentLengths.Nit } && number.All(char.IsAsciiDigit);
}
