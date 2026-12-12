using FluentValidation;
using QuoteHub.Application.Common.Pagination;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Validation;

public static class PaginationRules
{
    public static IRuleBuilderOptions<T, int?> ValidPage<T>(this IRuleBuilder<T, int?> rule) =>
        rule.GreaterThanOrEqualTo(PaginationLimits.FirstPage).WithMessage(Message.PageInvalid);

    public static IRuleBuilderOptions<T, int?> ValidPageSize<T>(this IRuleBuilder<T, int?> rule) =>
        rule.InclusiveBetween(1, PaginationLimits.MaxPageSize).WithMessage(Message.PageSizeInvalid);

    public static IRuleBuilderOptions<T, string?> ValidSortOrder<T>(this IRuleBuilder<T, string?> rule) =>
        rule.Must(SnakeCaseEnum.IsDefined<SortDirection>).WithMessage(Message.SortOrderInvalid);
}
