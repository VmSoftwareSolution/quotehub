using FluentValidation;
using QuoteHub.Application.Features.Quotes.ApproveQuote.Commands;
using QuoteHub.Application.Validation;

namespace QuoteHub.Application.Features.Quotes.ApproveQuote.Validators;

public sealed class ApproveQuoteCommandValidator : AbstractValidator<ApproveQuoteCommand>
{
    public ApproveQuoteCommandValidator()
    {
        RuleFor(x => x.Approval.Version).ValidVersion();
        RuleFor(x => x.Approval.Note).ValidNote();
    }
}
