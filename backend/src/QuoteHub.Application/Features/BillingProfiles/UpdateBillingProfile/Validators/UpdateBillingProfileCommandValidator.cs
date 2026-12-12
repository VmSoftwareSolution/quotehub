using FluentValidation;
using QuoteHub.Application.Features.BillingProfiles.UpdateBillingProfile.Commands;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Features.BillingProfiles.UpdateBillingProfile.Validators;

public sealed class UpdateBillingProfileCommandValidator : AbstractValidator<UpdateBillingProfileCommand>
{
    private const string _bankAccountNumber = @"^\s*[0-9][0-9-]{3,28}[0-9]\s*$";

    public UpdateBillingProfileCommandValidator()
    {
        RuleFor(x => x.Profile.DocumentIssuePlace).MaximumLength(100);
        RuleFor(x => x.Profile.EconomicActivities)
            .NotEmpty().WithMessage(Message.BillingProfileEconomicActivitiesRequired)
            .MaximumLength(100);
        RuleFor(x => x.Profile.TaxRegime)
            .NotEmpty().WithMessage(Message.BillingProfileTaxRegimeRequired)
            .MaximumLength(200);
        RuleFor(x => x.Profile.Address)
            .NotEmpty().WithMessage(Message.BillingProfileAddressRequired)
            .MaximumLength(200);
        RuleFor(x => x.Profile.City)
            .NotEmpty().WithMessage(Message.BillingProfileCityRequired)
            .MaximumLength(100);
        RuleFor(x => x.Profile.Phone)
            .NotEmpty().WithMessage(Message.BillingProfilePhoneRequired)
            .MaximumLength(30);
        RuleFor(x => x.Profile.Email)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage(Message.BillingProfileEmailRequired)
            .EmailAddress()
            .MaximumLength(254);
        RuleFor(x => x.Profile.BankName)
            .NotEmpty().WithMessage(Message.BillingProfileBankNameRequired)
            .MaximumLength(100);
        RuleFor(x => x.Profile.BankAccountType).IsInEnum();
        RuleFor(x => x.Profile.BankAccountNumber)
            .Matches(_bankAccountNumber).WithMessage(Message.BillingProfileBankAccountNumberInvalid);
        RuleFor(x => x.Profile.Declarations)
            .NotEmpty().WithMessage(Message.BillingProfileDeclarationsRequired)
            .MaximumLength(4000);
    }
}
