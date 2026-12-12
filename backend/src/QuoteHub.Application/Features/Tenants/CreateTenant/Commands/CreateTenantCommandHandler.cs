using QuoteHub.Application.Abstractions.Messaging;
using QuoteHub.Application.Common.Responses;
using QuoteHub.Application.Features.Tenants.CreateTenant.Dtos;
using QuoteHub.Application.Features.Tenants.CreateTenant.Mappers;
using QuoteHub.Application.Interfaces;
using QuoteHub.Domain.Entities;
using QuoteHub.Domain.Exceptions;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Features.Tenants.CreateTenant.Commands;

public sealed class CreateTenantCommandHandler(
    ITenantRepository tenantRepository,
    ITenantUserRepository userRepository,
    IUnitOfWork unitOfWork,
    IIdentityProvider identityProvider,
    TimeProvider timeProvider) : IRequestHandler<CreateTenantCommand, ResultDto<CreateTenantResponseDto>>
{
    private readonly ITenantRepository _tenantRepository = tenantRepository;
    private readonly ITenantUserRepository _userRepository = userRepository;
    private readonly IUnitOfWork _unitOfWork = unitOfWork;
    private readonly IIdentityProvider _identityProvider = identityProvider;
    private readonly TimeProvider _timeProvider = timeProvider;

    public async Task<ResultDto<CreateTenantResponseDto>> Handle(CreateTenantCommand request, CancellationToken cancellationToken)
    {
        await EnsureDocumentIsAvailableAsync(request.Tenant, cancellationToken);

        var now = _timeProvider.GetUtcNow();
        var tenant = request.Tenant.ToTenantEntity(now);

        var identityId = await CreateAdminInKeycloakAsync(request.Tenant.Admin, tenant, cancellationToken);
        var admin = request.Tenant.Admin.ToInitialAdminEntity(tenant, identityId, now);

        await SaveInDatabaseAsync(tenant, admin, cancellationToken);

        return CreateTenantMapper.ToResult(tenant, admin);
    }

    private async Task EnsureDocumentIsAvailableAsync(CreateTenantRequestDto tenant, CancellationToken cancellationToken)
    {
        if (await _tenantRepository.ExistsByDocumentAsync(tenant.DocumentType, tenant.DocumentNumber, cancellationToken))
        {
            throw new ConflictException(ErrorCode.TenantDocumentAlreadyRegistered, Message.TenantDocumentAlreadyRegistered);
        }
    }

    private Task<string> CreateAdminInKeycloakAsync(InitialAdminDto admin, TenantEntity tenant, CancellationToken cancellationToken) =>
        _identityProvider.CreateUserAsync(admin.ToNewIdentityUser(tenant), cancellationToken);

    private async Task SaveInDatabaseAsync(TenantEntity tenant, TenantUserEntity admin, CancellationToken cancellationToken)
    {
        _tenantRepository.Add(tenant);
        _userRepository.Add(admin);

        try
        {
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
        catch
        {
            await DeleteAdminFromKeycloakAsync(admin);
            throw;
        }
    }

    private Task DeleteAdminFromKeycloakAsync(TenantUserEntity admin)
        => _identityProvider.DeleteUserAsync(admin.IdentityId, CancellationToken.None);
}
