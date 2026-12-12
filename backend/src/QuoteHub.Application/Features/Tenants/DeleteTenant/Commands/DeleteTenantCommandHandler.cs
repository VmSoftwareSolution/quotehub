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
        var identityIds = await ListIdentitiesOnlyInThisTenantAsync(tenant, users, cancellationToken);
        await SetIdentitiesEnabledInKeycloakAsync(identityIds, false, cancellationToken);

        tenant.MarkInactive(users);

        await SaveInDatabaseAsync(identityIds, cancellationToken);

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
