using QuoteHub.Application.Abstractions.Messaging;
using QuoteHub.Application.Common.Responses;
using QuoteHub.Application.Features.Tenants.UpdateTenant.Dtos;
using QuoteHub.Application.Features.Tenants.UpdateTenant.Mappers;
using QuoteHub.Application.Interfaces;
using QuoteHub.Domain.Entities;
using QuoteHub.Domain.Exceptions;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Features.Tenants.UpdateTenant.Commands;

public sealed class UpdateTenantCommandHandler(
    ITenantRepository tenantRepository,
    ITenantUserRepository userRepository,
    IUnitOfWork unitOfWork,
    IIdentityProvider identityProvider,
    TimeProvider timeProvider) : IRequestHandler<UpdateTenantCommand, ResultDto<UpdateTenantResponseDto>>
{
    private readonly ITenantRepository _tenantRepository = tenantRepository;
    private readonly ITenantUserRepository _userRepository = userRepository;
    private readonly IUnitOfWork _unitOfWork = unitOfWork;
    private readonly IIdentityProvider _identityProvider = identityProvider;
    private readonly TimeProvider _timeProvider = timeProvider;

    public async Task<ResultDto<UpdateTenantResponseDto>> Handle(UpdateTenantCommand request, CancellationToken cancellationToken)
    {
        var tenant = await GetTenantAsync(request.TenantId, cancellationToken);
        var users = await ListUsersToSwitchAsync(tenant, request.Tenant, cancellationToken);
        var identityIds = await ListIdentitiesOnlyInThisTenantAsync(tenant, users, cancellationToken);

        await SetIdentitiesEnabledInKeycloakAsync(identityIds, request.Tenant.IsActive, cancellationToken);

        request.Tenant.ApplyTo(tenant, _timeProvider.GetUtcNow());
        users.ApplyActivation(request.Tenant.IsActive);

        await SaveInDatabaseAsync(identityIds, request.Tenant.IsActive, cancellationToken);

        return UpdateTenantMapper.ToResult(tenant);
    }

    private async Task<TenantEntity> GetTenantAsync(Guid tenantId, CancellationToken cancellationToken) =>
        await _tenantRepository.FindByIdAsync(tenantId, cancellationToken)
            ?? throw new NotFoundException(ErrorCode.TenantNotFound, Message.TenantNotFound);

    private async Task<IReadOnlyList<TenantUserEntity>> ListUsersToSwitchAsync(
        TenantEntity tenant, UpdateTenantRequestDto changes, CancellationToken cancellationToken) =>
        changes.ChangesActivation(tenant) ? await _userRepository.ListByTenantAsync(tenant.Id, cancellationToken) : [];

    private async Task<IReadOnlyList<string>> ListIdentitiesOnlyInThisTenantAsync(
        TenantEntity tenant, IReadOnlyList<TenantUserEntity> users, CancellationToken cancellationToken)
    {
        if (users.Count == 0)
        {
            return [];
        }

        var identityIds = users.ToIdentityIds();
        var activeElsewhere = await _userRepository.ListIdentitiesActiveInOtherTenantsAsync(tenant.Id, identityIds, cancellationToken);

        return identityIds.WithoutActiveElsewhere(activeElsewhere);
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
