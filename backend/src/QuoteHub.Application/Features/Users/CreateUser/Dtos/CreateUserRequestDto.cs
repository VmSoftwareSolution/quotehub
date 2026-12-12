using QuoteHub.Domain.Enums;

namespace QuoteHub.Application.Features.Users.CreateUser.Dtos;

public sealed record CreateUserRequestDto
{
    public required string DocumentNumber { get; init; }

    public required string FullName { get; init; }

    public required string Email { get; init; }

    public required UserRole Role { get; init; }

    public required string TemporaryPassword { get; init; }
}
