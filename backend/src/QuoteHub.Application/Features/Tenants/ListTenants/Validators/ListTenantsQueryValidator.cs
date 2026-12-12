using FluentValidation;
using QuoteHub.Application.Features.Tenants.ListTenants.Queries;
using QuoteHub.Application.Interfaces;
using QuoteHub.Application.Validation;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Features.Tenants.ListTenants.Validators;

public sealed class ListTenantsQueryValidator : AbstractValidator<ListTenantsQuery>
{
    private const string _digitsOnly = "^[0-9]+$";
    private const int _maxNameLength = 200;
    private const int _maxDocumentLength = 15;

    public ListTenantsQueryValidator()
    {
        RuleFor(x => x.Filter.Page).ValidPage();
        RuleFor(x => x.Filter.PageSize).ValidPageSize();
        RuleFor(x => x.Filter.SortOrder).ValidSortOrder();

        RuleFor(x => x.Filter.Name).MaximumLength(_maxNameLength);
        RuleFor(x => x.Filter.DocumentNumber)
            .Matches(_digitsOnly).WithMessage(Message.TenantDocumentNumberFilterInvalid)
            .MaximumLength(_maxDocumentLength)
            .When(x => !string.IsNullOrWhiteSpace(x.Filter.DocumentNumber));
        RuleFor(x => x.Filter.SortBy).Must(SnakeCaseEnum.IsDefined<TenantSortField>).WithMessage(Message.TenantSortByInvalid);
    }
}
