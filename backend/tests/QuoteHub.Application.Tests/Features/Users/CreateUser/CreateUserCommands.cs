using QuoteHub.Application.Features.Users.CreateUser.Commands;
using QuoteHub.Application.Features.Users.CreateUser.Dtos;
using QuoteHub.Domain.Enums;

namespace QuoteHub.Application.Tests.Features.Users.CreateUser;

internal static class CreateUserCommands
{
    public static CreateUserCommand Vendedor() => new(TenantUserEntities.TenantId, new CreateUserRequestDto
    {
        DocumentNumber = "1020304050",
        FullName = "  Laura Díaz ",
        Email = " Laura@Acme.CO ",
        Role = UserRole.Vendedor,
        TemporaryPassword = "Temporal123*",
    });

    public static CreateUserCommand With(Func<CreateUserRequestDto, CreateUserRequestDto> change)
    {
        var command = Vendedor();
        return command with { User = change(command.User) };
    }
}
