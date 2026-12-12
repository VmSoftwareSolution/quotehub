using QuoteHub.Application.Abstractions.Messaging;
using QuoteHub.Application.Common.Responses;
using QuoteHub.Application.Features.Users.UpdateUser.Dtos;

namespace QuoteHub.Application.Features.Users.UpdateUser.Commands;

public sealed record UpdateUserCommand(Guid TenantId, Guid UserId, string ActorIdentityId, UpdateUserRequestDto User)
    : IRequest<ResultDto<UpdateUserResponseDto>>;
