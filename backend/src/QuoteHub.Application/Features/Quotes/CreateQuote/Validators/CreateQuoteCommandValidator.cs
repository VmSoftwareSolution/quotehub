using FluentValidation;
using QuoteHub.Application.Features.Quotes.CreateQuote.Commands;
using QuoteHub.Application.Validation;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Features.Quotes.CreateQuote.Validators;

public sealed class CreateQuoteCommandValidator : AbstractValidator<CreateQuoteCommand>
{
    public CreateQuoteCommandValidator()
    {
        RuleFor(x => x.Quote.ClientId).ValidReference();
        RuleFor(x => x.Quote.QuoteReasonId).ValidReference();
        RuleFor(x => x.Quote.IssueCity).ValidIssueCity();
        RuleFor(x => x.Quote.IssueDate).ValidIssueDate();
        RuleFor(x => x.Quote.Amount).ValidQuoteAmount(Message.QuoteAmountInvalid);
        RuleFor(x => x.Quote.Description).ValidQuoteDescription();
        RuleFor(x => x.Quote.PeriodEnd).ValidPeriodEnd(x => x.Quote.PeriodStart);
        RuleFor(x => x.Quote.ContractReference).ValidContractReference();
        RuleFor(x => x.Quote.WithholdingOption).IsInEnum();
    }
}
