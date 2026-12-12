using QuoteHub.Application.Abstractions.Messaging;
using QuoteHub.Application.Common.Responses;
using QuoteHub.Application.Features.Users.UpdateUser.Dtos;
using QuoteHub.Application.Features.Users.UpdateUser.Mappers;
using QuoteHub.Application.Interfaces;
using QuoteHub.Domain.Entities;
using QuoteHub.Domain.Exceptions;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Features.Users.UpdateUser.Commands;

public sealed class UpdateUserCommandHandler(
    ITenantUserRepository userRepository,
    IUnitOfWork unitOfWork,
    IIdentityProvider identityProvider) : IRequestHandler<UpdateUserCommand, ResultDto<UpdateUserResponseDto>>
{
    private readonly ITenantUserRepository _userRepository = userRepository;
    private readonly IUnitOfWork _unitOfWork = unitOfWork;
    private readonly IIdentityProvider _identityProvider = identityProvider;

    public async Task<ResultDto<UpdateUserResponseDto>> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
    {
        var user = await GetUserAsync(request.TenantId, request.UserId, cancellationToken);
        EnsureIsNotChangingOwnAccess(user, request);

        var identityIds = await ListIdentitiesToSwitchAsync(user, request.User, cancellationToken);
        await SetIdentitiesEnabledInKeycloakAsync(identityIds, request.User.IsActive, cancellationToken);

        request.User.ApplyTo(user);

        await SaveInDatabaseAsync(identityIds, request.User.IsActive, cancellationToken);

        return UpdateUserMapper.ToResult(user);
    }

    private async Task<TenantUserEntity> GetUserAsync(Guid tenantId, Guid userId, CancellationToken cancellationToken) =>
        await _userRepository.FindByIdAsync(tenantId, userId, cancellationToken)
            ?? throw new NotFoundException(ErrorCode.UserNotFound, Message.UserNotFound);

    private static void EnsureIsNotChangingOwnAccess(TenantUserEntity user, UpdateUserCommand request)
    {
        if (user.IsSameIdentityAs(request.ActorIdentityId) && request.User.ChangesAccessOf(user))
        {
            throw new ConflictException(ErrorCode.UserCannotChangeOwnAccess, Message.UserCannotChangeOwnAccess);
        }
    }

    private async Task<IReadOnlyList<string>> ListIdentitiesToSwitchAsync(
        TenantUserEntity user, UpdateUserRequestDto changes, CancellationToken cancellationToken)
    {
        if (!changes.ChangesActivation(user))
        {
            return [];
        }

        var activeElsewhere = await _userRepository.ListIdentitiesActiveInOtherTenantsAsync(
            user.TenantId, [user.IdentityId], cancellationToken);

        return user.ToIdentityIds().WithoutActiveElsewhere(activeElsewhere);
    }

    private Task SetIdentitiesEnabledInKeycloakAsync(IReadOnlyList<string> identityIds, bool enabled, CancellationToken cancellationToken) =>
        identityIds.Count == 0
            ? Task.CompletedTask
            : _identityProvider.SetUsersEnabledAsync(identityIds, enabled, cancellationToken);

    private async Task SaveInDatabaseAsync(IReadOnlyList<string> identityIds, bool enabled, CancellationToken cancellationToken)
    {
        try
        {
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
        catch
        {
            await SetIdentitiesEnabledInKeycloakAsync(identityIds, !enabled, CancellationToken.None);
            throw;
        }
    }
}
