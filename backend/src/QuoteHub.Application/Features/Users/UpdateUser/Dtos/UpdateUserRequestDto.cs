using QuoteHub.Domain.Enums;

namespace QuoteHub.Application.Features.Users.UpdateUser.Dtos;

public sealed record UpdateUserRequestDto
{
    public required string DocumentNumber { get; init; }

    public required string FullName { get; init; }

    public required UserRole Role { get; init; }

    public required bool IsActive { get; init; }
}
