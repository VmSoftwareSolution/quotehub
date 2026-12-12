using FluentValidation;
using QuoteHub.Application.Features.Users.CreateUser.Commands;
using QuoteHub.Application.Validation;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Features.Users.CreateUser.Validators;

public sealed class CreateUserCommandValidator : AbstractValidator<CreateUserCommand>
{
    public CreateUserCommandValidator()
    {
        RuleFor(x => x.User.DocumentNumber).ValidUserDocumentNumber();
        RuleFor(x => x.User.FullName).ValidUserFullName();
        RuleFor(x => x.User.Email).NotEmpty().EmailAddress().MaximumLength(254);
        RuleFor(x => x.User.Role).IsInEnum();
        RuleFor(x => x.User.TemporaryPassword).NotEmpty().MinimumLength(8).MaximumLength(128);
        RuleFor(x => x.User.TemporaryPassword)
            .Must((command, password) => !string.Equals(password?.Trim(), command.User.Email?.Trim(), StringComparison.OrdinalIgnoreCase))
            .WithMessage(Message.UserTemporaryPasswordEqualsEmail)
            .When(x => !string.IsNullOrEmpty(x.User.TemporaryPassword));
    }
}
