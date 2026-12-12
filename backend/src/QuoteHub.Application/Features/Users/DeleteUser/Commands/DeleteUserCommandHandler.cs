using QuoteHub.Application.Abstractions.Messaging;
using QuoteHub.Application.Common.Responses;
using QuoteHub.Application.Features.Users.DeleteUser.Dtos;
using QuoteHub.Application.Features.Users.DeleteUser.Mappers;
using QuoteHub.Application.Interfaces;
using QuoteHub.Domain.Entities;
using QuoteHub.Domain.Exceptions;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Features.Users.DeleteUser.Commands;

public sealed class DeleteUserCommandHandler(
    ITenantUserRepository userRepository,
    IUnitOfWork unitOfWork,
    IIdentityProvider identityProvider) : IRequestHandler<DeleteUserCommand, ResultDto<DeleteUserResponseDto>>
{
    private readonly ITenantUserRepository _userRepository = userRepository;
    private readonly IUnitOfWork _unitOfWork = unitOfWork;
    private readonly IIdentityProvider _identityProvider = identityProvider;

    public async Task<ResultDto<DeleteUserResponseDto>> Handle(DeleteUserCommand request, CancellationToken cancellationToken)
    {
        var user = await GetUserAsync(request.TenantId, request.UserId, cancellationToken);
        EnsureIsNotOwnUser(user, request.ActorIdentityId);
        EnsureIsActive(user);

        var identityIds = await ListIdentitiesOnlyInThisTenantAsync(user, cancellationToken);
        await SetIdentitiesEnabledInKeycloakAsync(identityIds, false, cancellationToken);

        user.MarkInactive();

        await SaveInDatabaseAsync(identityIds, cancellationToken);

        return DeleteUserMapper.ToResult(user);
    }

    private async Task<TenantUserEntity> GetUserAsync(Guid tenantId, Guid userId, CancellationToken cancellationToken) =>
        await _userRepository.FindByIdAsync(tenantId, userId, cancellationToken)
            ?? throw new NotFoundException(ErrorCode.UserNotFound, Message.UserNotFound);

    private static void EnsureIsNotOwnUser(TenantUserEntity user, string actorIdentityId)
    {
        if (user.IsSameIdentityAs(actorIdentityId))
        {
            throw new ConflictException(ErrorCode.UserCannotChangeOwnAccess, Message.UserCannotChangeOwnAccess);
        }
    }

    private static void EnsureIsActive(TenantUserEntity user)
    {
        if (!user.IsActive)
        {
            throw new ConflictException(ErrorCode.UserAlreadyInactive, Message.UserAlreadyInactive);
        }
    }

    private async Task<IReadOnlyList<string>> ListIdentitiesOnlyInThisTenantAsync(TenantUserEntity user, CancellationToken cancellationToken)
    {
        var activeElsewhere = await _userRepository.ListIdentitiesActiveInOtherTenantsAsync(
            user.TenantId, [user.IdentityId], cancellationToken);

        return user.ToIdentityIds().WithoutActiveElsewhere(activeElsewhere);
    }

    private Task SetIdentitiesEnabledInKeycloakAsync(IReadOnlyList<string> identityIds, bool enabled, CancellationToken cancellationToken) =>
        identityIds.Count == 0
            ? Task.CompletedTask
            : _identityProvider.SetUsersEnabledAsync(identityIds, enabled, cancellationToken);

    private async Task SaveInDatabaseAsync(IReadOnlyList<string> identityIds, CancellationToken cancellationToken)
    {
        try
        {
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
        catch
        {
            await SetIdentitiesEnabledInKeycloakAsync(identityIds, true, CancellationToken.None);
            throw;
        }
    }
}
