using QuoteHub.Application.Abstractions.Messaging;
using QuoteHub.Application.Common.Responses;
using QuoteHub.Application.Features.Users.CreateUser.Dtos;

namespace QuoteHub.Application.Features.Users.CreateUser.Commands;

public sealed record CreateUserCommand(Guid TenantId, CreateUserRequestDto User) : IRequest<ResultDto<CreateUserResponseDto>>;
