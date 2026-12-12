using QuoteHub.Application.Abstractions.Messaging;
using QuoteHub.Application.Common.Responses;
using QuoteHub.Application.Features.Users.GetUser.Dtos;
using QuoteHub.Application.Features.Users.GetUser.Mappers;
using QuoteHub.Application.Interfaces;
using QuoteHub.Domain.Entities;
using QuoteHub.Domain.Exceptions;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Features.Users.GetUser.Queries;

public sealed class GetUserQueryHandler(ITenantUserRepository userRepository) : IRequestHandler<GetUserQuery, ResultDto<UserDetailDto>>
{
    private readonly ITenantUserRepository _userRepository = userRepository;

    public async Task<ResultDto<UserDetailDto>> Handle(GetUserQuery request, CancellationToken cancellationToken)
    {
        var user = await GetUserAsync(request.TenantId, request.UserId, cancellationToken);

        return user.ToResult();
    }

    private async Task<TenantUserEntity> GetUserAsync(Guid tenantId, Guid userId, CancellationToken cancellationToken) =>
        await _userRepository.FindByIdAsync(tenantId, userId, cancellationToken)
            ?? throw new NotFoundException(ErrorCode.UserNotFound, Message.UserNotFound);
}
