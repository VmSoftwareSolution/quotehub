using FluentValidation;
using QuoteHub.Application.Features.QuoteReasons.CreateQuoteReason.Commands;
using QuoteHub.Application.Validation;

namespace QuoteHub.Application.Features.QuoteReasons.CreateQuoteReason.Validators;

public sealed class CreateQuoteReasonCommandValidator : AbstractValidator<CreateQuoteReasonCommand>
{
    public CreateQuoteReasonCommandValidator()
    {
        RuleFor(x => x.QuoteReason.Name).ValidQuoteReasonName();
        RuleFor(x => x.QuoteReason.Abbreviation).ValidQuoteReasonAbbreviation();
        RuleFor(x => x.QuoteReason.Description).ValidQuoteReasonDescription();
    }
}
