using NSubstitute;
using NSubstitute.ExceptionExtensions;
using QuoteHub.Application.Features.Tenants.UpdateTenant.Commands;
using QuoteHub.Application.Interfaces;
using QuoteHub.Domain.Entities;
using QuoteHub.Domain.Exceptions;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Tests.Features.Tenants.UpdateTenant;

public class UpdateTenantCommandHandlerTests
{
    private const string AdminIdentityId = "6b0f8a52-3c1e-4c7a-9d3e-2f1a0b9c8d7e";

    private readonly ITenantRepository _tenantRepository = Substitute.For<ITenantRepository>();
    private readonly ITenantUserRepository _userRepository = Substitute.For<ITenantUserRepository>();
    private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();
    private readonly IIdentityProvider _identityProvider = Substitute.For<IIdentityProvider>();
    private readonly TenantEntity _tenant = TenantEntities.Acme("8001972684");
    private readonly TenantUserEntity _admin;
    private readonly UpdateTenantCommandHandler _handler;

    public UpdateTenantCommandHandlerTests()
    {
        _admin = TenantEntities.Admin(_tenant, AdminIdentityId);
        _tenantRepository.FindByIdAsync(_tenant.Id, Arg.Any<CancellationToken>()).Returns(_tenant);
        _userRepository.ListByTenantAsync(_tenant.Id, Arg.Any<CancellationToken>()).Returns([_admin]);
        _userRepository.ListIdentitiesActiveInOtherTenantsAsync(_tenant.Id, Arg.Any<IReadOnlyList<string>>(), Arg.Any<CancellationToken>())
            .Returns([]);

        _handler = new UpdateTenantCommandHandler(_tenantRepository, _userRepository, _unitOfWork, _identityProvider, TimeProvider.System);
    }

    private UpdateTenantCommand Deactivate()
    {
        var command = UpdateTenantCommands.Juridica(_tenant.Id);
        return command with { Tenant = command.Tenant with { IsActive = false } };
    }

    [Fact]
    public async Task Handle_SameStatus_SavesChangesWithoutTouchingKeycloak()
    {
        var result = await _handler.Handle(UpdateTenantCommands.Juridica(_tenant.Id), CancellationToken.None);

        Assert.Equal(Message.TenantUpdated, result.Message);
        Assert.Equal(_tenant.Id, result.Results.TenantId);
        Assert.Equal("Acme Colombia", _tenant.DisplayName);
        Assert.Equal(["8001972684", "900123456"], _tenant.Ruts.Select(r => r.Rut));
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
        await _identityProvider.DidNotReceiveWithAnyArgs().SetUsersEnabledAsync(default!, default, default);
        await _userRepository.DidNotReceiveWithAnyArgs().ListByTenantAsync(default, default);
    }

    [Fact]
    public async Task Handle_Deactivate_DisablesUsersInKeycloakAndMarksThemInactive()
    {
        await _handler.Handle(Deactivate(), CancellationToken.None);

        await _identityProvider.Received(1).SetUsersEnabledAsync(
            Arg.Is<IReadOnlyList<string>>(ids => ids.SequenceEqual(new[] { AdminIdentityId })), false, Arg.Any<CancellationToken>());
        Assert.False(_tenant.IsActive);
        Assert.False(_admin.IsActive);
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_Reactivate_EnablesUsersInKeycloakAndMarksThemActive()
    {
        _tenant.IsActive = false;
        _admin.IsActive = false;

        await _handler.Handle(UpdateTenantCommands.Juridica(_tenant.Id), CancellationToken.None);

        await _identityProvider.Received(1).SetUsersEnabledAsync(
            Arg.Is<IReadOnlyList<string>>(ids => ids.SequenceEqual(new[] { AdminIdentityId })), true, Arg.Any<CancellationToken>());
        Assert.True(_tenant.IsActive);
        Assert.True(_admin.IsActive);
    }

    [Fact]
    public async Task Handle_UnknownTenant_ThrowsNotFoundWithoutSaving()
    {
        var exception = await Assert.ThrowsAsync<NotFoundException>(() =>
            _handler.Handle(UpdateTenantCommands.Juridica(Guid.CreateVersion7()), CancellationToken.None));

        Assert.Equal(ErrorCode.TenantNotFound, exception.Code);
        await _unitOfWork.DidNotReceiveWithAnyArgs().SaveChangesAsync(default);
    }

    [Fact]
    public async Task Handle_KeycloakFails_PropagatesWithoutSaving()
    {
        _identityProvider.SetUsersEnabledAsync(Arg.Any<IReadOnlyList<string>>(), false, Arg.Any<CancellationToken>())
            .ThrowsAsync(new HttpRequestException("keycloak down"));

        await Assert.ThrowsAsync<HttpRequestException>(() => _handler.Handle(Deactivate(), CancellationToken.None));

        await _unitOfWork.DidNotReceiveWithAnyArgs().SaveChangesAsync(default);
        Assert.True(_tenant.IsActive);
    }

    [Fact]
    public async Task Handle_DatabaseFailsAfterDeactivating_ReenablesUsersAndRethrows()
    {
        _unitOfWork.SaveChangesAsync(Arg.Any<CancellationToken>()).ThrowsAsync(new TimeoutException("db down"));

        await Assert.ThrowsAsync<TimeoutException>(() => _handler.Handle(Deactivate(), CancellationToken.None));

        await _identityProvider.Received(1).SetUsersEnabledAsync(
            Arg.Is<IReadOnlyList<string>>(ids => ids.SequenceEqual(new[] { AdminIdentityId })), true, CancellationToken.None);
    }

    [Fact]
    public async Task Handle_DatabaseFailsWithoutStatusChange_DoesNotTouchKeycloak()
    {
        _unitOfWork.SaveChangesAsync(Arg.Any<CancellationToken>()).ThrowsAsync(new TimeoutException("db down"));

        await Assert.ThrowsAsync<TimeoutException>(() => _handler.Handle(UpdateTenantCommands.Juridica(_tenant.Id), CancellationToken.None));

        await _identityProvider.DidNotReceiveWithAnyArgs().SetUsersEnabledAsync(default!, default, default);
    }

    [Fact]
    public async Task Handle_DeactivateWithUserActiveInAnotherTenant_OnlyDisablesTheOthers()
    {
        var seller = TenantEntities.Admin(_tenant, "seller-identity");
        _userRepository.ListByTenantAsync(_tenant.Id, Arg.Any<CancellationToken>()).Returns([_admin, seller]);
        _userRepository.ListIdentitiesActiveInOtherTenantsAsync(_tenant.Id, Arg.Any<IReadOnlyList<string>>(), Arg.Any<CancellationToken>())
            .Returns([AdminIdentityId]);

        await _handler.Handle(Deactivate(), CancellationToken.None);

        await _identityProvider.Received(1).SetUsersEnabledAsync(
            Arg.Is<IReadOnlyList<string>>(ids => ids.SequenceEqual(new[] { "seller-identity" })), false, Arg.Any<CancellationToken>());
        Assert.False(_admin.IsActive);
        Assert.False(seller.IsActive);
    }

    [Fact]
    public async Task Handle_DatabaseFailsAfterReactivating_DoesNotDisableAccountsActiveElsewhere()
    {
        _tenant.IsActive = false;
        _admin.IsActive = false;
        _userRepository.ListIdentitiesActiveInOtherTenantsAsync(_tenant.Id, Arg.Any<IReadOnlyList<string>>(), Arg.Any<CancellationToken>())
            .Returns([AdminIdentityId]);
        _unitOfWork.SaveChangesAsync(Arg.Any<CancellationToken>()).ThrowsAsync(new TimeoutException("db down"));

        await Assert.ThrowsAsync<TimeoutException>(() => _handler.Handle(UpdateTenantCommands.Juridica(_tenant.Id), CancellationToken.None));

        await _identityProvider.DidNotReceiveWithAnyArgs().SetUsersEnabledAsync(default!, default, default);
    }
}
