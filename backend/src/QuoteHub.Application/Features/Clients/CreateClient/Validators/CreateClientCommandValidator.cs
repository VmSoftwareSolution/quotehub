using FluentValidation;
using QuoteHub.Application.Features.Clients.CreateClient.Commands;
using QuoteHub.Application.Validation;

namespace QuoteHub.Application.Features.Clients.CreateClient.Validators;

public sealed class CreateClientCommandValidator : AbstractValidator<CreateClientCommand>
{
    public CreateClientCommandValidator()
    {
        RuleFor(x => x.Client.Name).ValidClientName();
        RuleFor(x => x.Client.DocumentType).IsInEnum();
        RuleFor(x => x.Client.DocumentNumber).ValidClientDocumentNumber(x => x.Client.DocumentType);
        RuleFor(x => x.Client.VerificationDigit).ValidClientVerificationDigit(x => x.Client.DocumentType, x => x.Client.DocumentNumber);
        RuleFor(x => x.Client.Address).ValidClientAddress();
        RuleFor(x => x.Client.City).ValidClientCity();
        RuleFor(x => x.Client.ContactName).ValidClientContactName();
        RuleFor(x => x.Client.ContactEmail).ValidClientContactEmail();
        RuleFor(x => x.Client.ContactPhone).ValidClientContactPhone();
    }
}
