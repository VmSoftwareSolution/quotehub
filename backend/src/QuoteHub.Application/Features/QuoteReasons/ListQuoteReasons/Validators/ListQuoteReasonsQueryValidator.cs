using FluentValidation;
using QuoteHub.Application.Features.QuoteReasons.ListQuoteReasons.Queries;
using QuoteHub.Application.Interfaces;
using QuoteHub.Application.Validation;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Features.QuoteReasons.ListQuoteReasons.Validators;

public sealed class ListQuoteReasonsQueryValidator : AbstractValidator<ListQuoteReasonsQuery>
{
    public ListQuoteReasonsQueryValidator()
    {
        RuleFor(x => x.Filter.Page).ValidPage();
        RuleFor(x => x.Filter.PageSize).ValidPageSize();
        RuleFor(x => x.Filter.SortOrder).ValidSortOrder();

        RuleFor(x => x.Filter.Search).MaximumLength(QuoteReasonRules.MaxDescriptionLength);
        RuleFor(x => x.Filter.SortBy)
            .Must(SnakeCaseEnum.IsDefined<QuoteReasonSortField>)
            .WithMessage(Message.QuoteReasonSortByInvalid);
    }
}
