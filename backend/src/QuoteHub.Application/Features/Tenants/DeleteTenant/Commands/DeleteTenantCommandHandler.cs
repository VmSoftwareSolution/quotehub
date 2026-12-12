using QuoteHub.Application.Abstractions.Messaging;
using QuoteHub.Application.Common.Responses;
using QuoteHub.Application.Features.Tenants.DeleteTenant.Dtos;
using QuoteHub.Application.Features.Tenants.DeleteTenant.Mappers;
using QuoteHub.Application.Interfaces;
using QuoteHub.Domain.Entities;
using QuoteHub.Domain.Exceptions;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Features.Tenants.DeleteTenant.Commands;

public sealed class DeleteTenantCommandHandler(
    ITenantRepository tenantRepository,
    ITenantUserRepository userRepository,
    IUnitOfWork unitOfWork,
    IIdentityProvider identityProvider) : IRequestHandler<DeleteTenantCommand, ResultDto<DeleteTenantResponseDto>>
{
    private readonly ITenantRepository _tenantRepository = tenantRepository;
    private readonly ITenantUserRepository _userRepository = userRepository;
    private readonly IUnitOfWork _unitOfWork = unitOfWork;
    private readonly IIdentityProvider _identityProvider = identityProvider;

    public async Task<ResultDto<DeleteTenantResponseDto>> Handle(DeleteTenantCommand request, CancellationToken cancellationToken)
    {
        var tenant = await GetTenantAsync(request.TenantId, cancellationToken);
        EnsureIsActive(tenant);

        var users = await _userRepository.ListByTenantAsync(tenant.Id, cancellationToken);
        await SetUsersEnabledInKeycloakAsync(users, false, cancellationToken);

        tenant.MarkInactive(users);

        await SaveInDatabaseAsync(users, cancellationToken);

        return DeleteTenantMapper.ToResult(tenant);
    }

    private async Task<TenantEntity> GetTenantAsync(Guid tenantId, CancellationToken cancellationToken) =>
        await _tenantRepository.FindByIdAsync(tenantId, cancellationToken)
            ?? throw new NotFoundException(ErrorCode.TenantNotFound, Message.TenantNotFound);

    private static void EnsureIsActive(TenantEntity tenant)
    {
        if (!tenant.IsActive)
        {
            throw new ConflictException(ErrorCode.TenantAlreadyInactive, Message.TenantAlreadyInactive);
        }
    }

    private Task SetUsersEnabledInKeycloakAsync(IReadOnlyList<TenantUserEntity> users, bool enabled, CancellationToken cancellationToken) =>
        users.Count == 0
            ? Task.CompletedTask
            : _identityProvider.SetUsersEnabledAsync(users.ToIdentityIds(), enabled, cancellationToken);

    private async Task SaveInDatabaseAsync(IReadOnlyList<TenantUserEntity> users, CancellationToken cancellationToken)
    {
        try
        {
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
        catch
        {
            await SetUsersEnabledInKeycloakAsync(users, true, CancellationToken.None);
            throw;
        }
    }
}
