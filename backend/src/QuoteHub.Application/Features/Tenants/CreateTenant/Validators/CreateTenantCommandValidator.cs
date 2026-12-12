using FluentValidation;
using QuoteHub.Application.Features.Tenants.CreateTenant.Commands;
using QuoteHub.Application.Features.Tenants.CreateTenant.Dtos;
using QuoteHub.Application.Validation;
using QuoteHub.Domain.Enums;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Features.Tenants.CreateTenant.Validators;

public sealed class CreateTenantCommandValidator : AbstractValidator<CreateTenantCommand>
{
    private const string _digitsOnly = "^[0-9]+$";
    private const int _maxDocumentLength = 15;

    public CreateTenantCommandValidator()
    {
        RuleFor(x => x.Tenant.PersonType).IsInEnum();
        RuleFor(x => x.Tenant.DocumentType).IsInEnum();

        RuleFor(x => x.Tenant.DisplayName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.Tenant.LegalName).MaximumLength(200);
        RuleFor(x => x.Tenant.DocumentNumber).NotEmpty().Matches(_digitsOnly).MaximumLength(_maxDocumentLength);
        RuleFor(x => x.Tenant.VerificationDigit).InclusiveBetween(0, 9);
        RuleFor(x => x.Tenant.Ruts).ValidRutList();
        RuleForEach(x => x.Tenant.Ruts).ValidRut();

        When(x => x.Tenant.PersonType == PersonType.Juridica, ApplyJuridicaRules);
        When(x => x.Tenant.PersonType == PersonType.Natural, ApplyNaturalRules);

        RuleFor(x => x.Tenant.Admin)
            .NotNull()
            .SetValidator((command, _) => new InitialAdminValidator(command.Tenant.PersonType));
    }

    private void ApplyJuridicaRules()
    {
        RuleFor(x => x.Tenant.DocumentType).Equal(DocumentType.NIT).WithMessage(Message.TenantJuridicaRequiresNit);
        RuleFor(x => x.Tenant.DocumentNumber)
            .Length(IdentityDocumentLengths.Nit).WithMessage(Message.TenantNitLengthInvalid)
            .When(x => IsDigits(x.Tenant.DocumentNumber));
        RuleFor(x => x.Tenant.LegalName).NotEmpty().WithMessage(Message.TenantLegalNameRequired);
        RuleFor(x => x.Tenant.VerificationDigit)
            .NotNull().WithMessage(Message.TenantVerificationDigitRequired)
            .Must((command, digit) => MatchesNit(command.Tenant.DocumentNumber, digit))
            .WithMessage(Message.TenantVerificationDigitInvalid)
            .When(x => IsCompleteNit(x.Tenant.DocumentNumber), ApplyConditionTo.CurrentValidator);
    }

    private void ApplyNaturalRules()
    {
        RuleFor(x => x.Tenant.DocumentType).Equal(DocumentType.CC).WithMessage(Message.TenantNaturalRequiresCc);
        RuleFor(x => x.Tenant.DocumentNumber)
            .Length(IdentityDocumentLengths.MinCc, IdentityDocumentLengths.MaxCc).WithMessage(Message.CcLengthInvalid)
            .When(x => IsDigits(x.Tenant.DocumentNumber));
        RuleFor(x => x.Tenant.LegalName).Empty().WithMessage(Message.TenantLegalNameNotAllowed);
        RuleFor(x => x.Tenant.VerificationDigit).Null().WithMessage(Message.TenantVerificationDigitNotAllowed);
    }

    private static bool MatchesNit(string documentNumber, int? digit) =>
        digit is null || NitVerificationDigit.Calculate(documentNumber) == digit;

    private static bool IsCompleteNit(string? value) => IsDigits(value) && value!.Length == IdentityDocumentLengths.Nit;

    private static bool IsDigits(string? value) =>
        !string.IsNullOrEmpty(value) && value.Length <= _maxDocumentLength && value.All(char.IsAsciiDigit);

    private sealed class InitialAdminValidator : AbstractValidator<InitialAdminDto>
    {
        public InitialAdminValidator(PersonType tenantPersonType)
        {
            RuleFor(x => x.DocumentNumber)
                .Matches(_digitsOnly)
                .Length(IdentityDocumentLengths.MinCc, IdentityDocumentLengths.MaxCc).WithMessage(Message.CcLengthInvalid);
            RuleFor(x => x.FullName).MaximumLength(150);
            RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(254);
            RuleFor(x => x.TemporaryPassword).NotEmpty().MinimumLength(8).MaximumLength(128);
            RuleFor(x => x.TemporaryPassword)
                .Must((admin, password) => !string.Equals(password?.Trim(), admin.Email?.Trim(), StringComparison.OrdinalIgnoreCase))
                .WithMessage(Message.UserTemporaryPasswordEqualsEmail)
                .When(x => !string.IsNullOrEmpty(x.TemporaryPassword));

            When(_ => tenantPersonType == PersonType.Juridica, () =>
            {
                RuleFor(x => x.DocumentNumber).NotEmpty().WithMessage(Message.UserAdminDocumentNumberRequired);
                RuleFor(x => x.FullName).NotEmpty().WithMessage(Message.UserAdminFullNameRequired);
            });
        }
    }
}
