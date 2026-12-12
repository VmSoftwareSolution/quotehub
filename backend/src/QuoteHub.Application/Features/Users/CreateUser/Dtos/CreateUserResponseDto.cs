namespace QuoteHub.Application.Features.Users.CreateUser.Dtos;

public sealed record CreateUserResponseDto(Guid UserId, bool HasExistingAccount);
