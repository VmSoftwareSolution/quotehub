using FluentValidation;
using QuoteHub.Application.Features.Users.UpdateUser.Commands;
using QuoteHub.Application.Validation;

namespace QuoteHub.Application.Features.Users.UpdateUser.Validators;

public sealed class UpdateUserCommandValidator : AbstractValidator<UpdateUserCommand>
{
    public UpdateUserCommandValidator()
    {
        RuleFor(x => x.User.DocumentNumber).ValidUserDocumentNumber();
        RuleFor(x => x.User.FullName).ValidUserFullName();
        RuleFor(x => x.User.Role).IsInEnum();
    }
}
