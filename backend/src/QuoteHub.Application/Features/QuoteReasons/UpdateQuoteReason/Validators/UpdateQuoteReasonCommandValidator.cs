using FluentValidation;
using QuoteHub.Application.Features.QuoteReasons.UpdateQuoteReason.Commands;
using QuoteHub.Application.Validation;

namespace QuoteHub.Application.Features.QuoteReasons.UpdateQuoteReason.Validators;

public sealed class UpdateQuoteReasonCommandValidator : AbstractValidator<UpdateQuoteReasonCommand>
{
    public UpdateQuoteReasonCommandValidator()
    {
        RuleFor(x => x.QuoteReason.Name).ValidQuoteReasonName();
        RuleFor(x => x.QuoteReason.Abbreviation).ValidQuoteReasonAbbreviation();
        RuleFor(x => x.QuoteReason.Description).ValidQuoteReasonDescription();
    }
}
