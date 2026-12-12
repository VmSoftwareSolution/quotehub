using FluentValidation;
using QuoteHub.Application.Features.Users.ListUsers.Queries;
using QuoteHub.Application.Interfaces;
using QuoteHub.Application.Validation;
using QuoteHub.Domain.Enums;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Features.Users.ListUsers.Validators;

public sealed class ListUsersQueryValidator : AbstractValidator<ListUsersQuery>
{
    private const int _maxSearchLength = 254;

    public ListUsersQueryValidator()
    {
        RuleFor(x => x.Filter.Page).ValidPage();
        RuleFor(x => x.Filter.PageSize).ValidPageSize();
        RuleFor(x => x.Filter.SortOrder).ValidSortOrder();

        RuleFor(x => x.Filter.Search).MaximumLength(_maxSearchLength);
        RuleFor(x => x.Filter.Role).Must(SnakeCaseEnum.IsDefined<UserRole>).WithMessage(Message.UserRoleFilterInvalid);
        RuleFor(x => x.Filter.SortBy).Must(SnakeCaseEnum.IsDefined<UserSortField>).WithMessage(Message.UserSortByInvalid);
    }
}
