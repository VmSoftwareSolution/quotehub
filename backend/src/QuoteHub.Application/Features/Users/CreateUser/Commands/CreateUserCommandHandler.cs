using QuoteHub.Application.Abstractions.Messaging;
using QuoteHub.Application.Common.Responses;
using QuoteHub.Application.Features.Users.CreateUser.Dtos;
using QuoteHub.Application.Features.Users.CreateUser.Mappers;
using QuoteHub.Application.Interfaces;
using QuoteHub.Domain.Entities;
using QuoteHub.Domain.Exceptions;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Features.Users.CreateUser.Commands;

public sealed class CreateUserCommandHandler(
    ITenantUserRepository userRepository,
    IUnitOfWork unitOfWork,
    IIdentityProvider identityProvider,
    TimeProvider timeProvider) : IRequestHandler<CreateUserCommand, ResultDto<CreateUserResponseDto>>
{
    private readonly ITenantUserRepository _userRepository = userRepository;
    private readonly IUnitOfWork _unitOfWork = unitOfWork;
    private readonly IIdentityProvider _identityProvider = identityProvider;
    private readonly TimeProvider _timeProvider = timeProvider;

    public async Task<ResultDto<CreateUserResponseDto>> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        await EnsureIsNotInTenantAsync(request.TenantId, request.User, cancellationToken);

        var identity = await ProvisionInKeycloakAsync(request.User, cancellationToken);
        var user = request.User.ToTenantUserEntity(request.TenantId, identity, _timeProvider.GetUtcNow());

        await SaveInDatabaseAsync(user, identity, cancellationToken);

        return CreateUserMapper.ToResult(user, identity);
    }

    private async Task EnsureIsNotInTenantAsync(Guid tenantId, CreateUserRequestDto user, CancellationToken cancellationToken)
    {
        var existing = await _userRepository.FindByEmailAsync(tenantId, user.ToNormalizedEmail(), cancellationToken);

        if (existing is { IsActive: true })
        {
            throw new ConflictException(ErrorCode.UserAlreadyInTenant, Message.UserAlreadyInTenant);
        }

        if (existing is { IsActive: false })
        {
            throw new ConflictException(ErrorCode.UserInactiveInTenant, Message.UserInactiveInTenant);
        }
    }

    private Task<ProvisionedIdentity> ProvisionInKeycloakAsync(CreateUserRequestDto user, CancellationToken cancellationToken) =>
        _identityProvider.ProvisionUserAsync(user.ToNewIdentityUser(), cancellationToken);

    private async Task SaveInDatabaseAsync(TenantUserEntity user, ProvisionedIdentity identity, CancellationToken cancellationToken)
    {
        _userRepository.Add(user);

        try
        {
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
        catch
        {
            await UndoProvisioningAsync(identity);
            throw;
        }
    }

    private Task UndoProvisioningAsync(ProvisionedIdentity identity) => identity switch
    {
        { IsNew: true } => _identityProvider.DeleteUserAsync(identity.IdentityId, CancellationToken.None),
        { WasDisabled: true } => _identityProvider.SetUsersEnabledAsync([identity.IdentityId], false, CancellationToken.None),
        _ => Task.CompletedTask,
    };
}
