using FluentValidation;
using QuoteHub.Application.Features.Clients.ListClients.Queries;
using QuoteHub.Application.Interfaces;
using QuoteHub.Application.Validation;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Features.Clients.ListClients.Validators;

public sealed class ListClientsQueryValidator : AbstractValidator<ListClientsQuery>
{
    public ListClientsQueryValidator()
    {
        RuleFor(x => x.Filter.Page).ValidPage();
        RuleFor(x => x.Filter.PageSize).ValidPageSize();
        RuleFor(x => x.Filter.SortOrder).ValidSortOrder();

        RuleFor(x => x.Filter.Search).MaximumLength(ClientRules.MaxNameLength);
        RuleFor(x => x.Filter.SortBy)
            .Must(SnakeCaseEnum.IsDefined<ClientSortField>)
            .WithMessage(Message.ClientSortByInvalid);
    }
}
