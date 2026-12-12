using FluentValidation;
using QuoteHub.Application.Features.Quotes.ChangeQuoteStatus.Commands;
using QuoteHub.Application.Validation;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Features.Quotes.ChangeQuoteStatus.Validators;

public sealed class ChangeQuoteStatusCommandValidator : AbstractValidator<ChangeQuoteStatusCommand>
{
    public ChangeQuoteStatusCommandValidator()
    {
        RuleFor(x => x.Change.Status).IsInEnum().WithMessage(Message.QuoteTargetStatusInvalid);
        RuleFor(x => x.Change.Version).ValidVersion();
        RuleFor(x => x.Change.Note).ValidNote();
    }
}
