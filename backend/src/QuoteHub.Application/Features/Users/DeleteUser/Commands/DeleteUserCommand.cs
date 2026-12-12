using QuoteHub.Application.Abstractions.Messaging;
using QuoteHub.Application.Common.Responses;
using QuoteHub.Application.Features.Users.DeleteUser.Dtos;

namespace QuoteHub.Application.Features.Users.DeleteUser.Commands;

public sealed record DeleteUserCommand(Guid TenantId, Guid UserId, string ActorIdentityId) : IRequest<ResultDto<DeleteUserResponseDto>>;
