using FluentValidation;
using QuoteHub.Application.Features.Quotes.ListQuotes.Queries;
using QuoteHub.Application.Interfaces;
using QuoteHub.Application.Validation;
using QuoteHub.Domain.Enums;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Features.Quotes.ListQuotes.Validators;

public sealed class ListQuotesQueryValidator : AbstractValidator<ListQuotesQuery>
{
    public ListQuotesQueryValidator()
    {
        RuleFor(x => x.Filter.Page).ValidPage();
        RuleFor(x => x.Filter.PageSize).ValidPageSize();
        RuleFor(x => x.Filter.SortOrder).ValidSortOrder();

        RuleFor(x => x.Filter.Search).MaximumLength(ClientRules.MaxNameLength);
        RuleFor(x => x.Filter.Status)
            .Must(SnakeCaseEnum.IsDefined<QuoteStatus>)
            .WithMessage(Message.QuoteStatusFilterInvalid);
        RuleFor(x => x.Filter.IssuedTo)
            .GreaterThanOrEqualTo(x => x.Filter.IssuedFrom)
            .When(x => x.Filter.IssuedFrom is not null && x.Filter.IssuedTo is not null)
            .WithMessage(Message.QuoteIssuedRangeInvalid);
        RuleFor(x => x.Filter.AmountMin).GreaterThanOrEqualTo(0).WithMessage(Message.QuoteAmountFilterInvalid);
        RuleFor(x => x.Filter.AmountMax)
            .Cascade(CascadeMode.Stop)
            .GreaterThanOrEqualTo(0).WithMessage(Message.QuoteAmountFilterInvalid)
            .GreaterThanOrEqualTo(x => x.Filter.AmountMin)
            .When(x => x.Filter.AmountMin is not null && x.Filter.AmountMax is not null)
            .WithMessage(Message.QuoteAmountRangeInvalid);
        RuleFor(x => x.Filter.SortBy)
            .Must(SnakeCaseEnum.IsDefined<QuoteSortField>)
            .WithMessage(Message.QuoteSortByInvalid);
    }
}
