using NSubstitute;
using NSubstitute.ExceptionExtensions;
using QuoteHub.Application.Features.Tenants.DeleteTenant.Commands;
using QuoteHub.Application.Interfaces;
using QuoteHub.Domain.Entities;
using QuoteHub.Domain.Exceptions;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Tests.Features.Tenants.DeleteTenant;

public class DeleteTenantCommandHandlerTests
{
    private const string AdminIdentityId = "6b0f8a52-3c1e-4c7a-9d3e-2f1a0b9c8d7e";

    private readonly ITenantRepository _tenantRepository = Substitute.For<ITenantRepository>();
    private readonly ITenantUserRepository _userRepository = Substitute.For<ITenantUserRepository>();
    private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();
    private readonly IIdentityProvider _identityProvider = Substitute.For<IIdentityProvider>();
    private readonly TenantEntity _tenant = TenantEntities.Acme();
    private readonly TenantUserEntity _admin;
    private readonly DeleteTenantCommandHandler _handler;

    public DeleteTenantCommandHandlerTests()
    {
        _admin = TenantEntities.Admin(_tenant, AdminIdentityId);
        _tenantRepository.FindByIdAsync(_tenant.Id, Arg.Any<CancellationToken>()).Returns(_tenant);
        _userRepository.ListByTenantAsync(_tenant.Id, Arg.Any<CancellationToken>()).Returns([_admin]);
        _userRepository.ListIdentitiesActiveInOtherTenantsAsync(_tenant.Id, Arg.Any<IReadOnlyList<string>>(), Arg.Any<CancellationToken>())
            .Returns([]);

        _handler = new DeleteTenantCommandHandler(_tenantRepository, _userRepository, _unitOfWork, _identityProvider);
    }

    [Fact]
    public async Task Handle_ActiveTenant_DisablesUsersInKeycloakThenMarksEverythingInactive()
    {
        var result = await _handler.Handle(new DeleteTenantCommand(_tenant.Id), CancellationToken.None);

        Assert.Equal(Message.TenantDeleted, result.Message);
        Assert.Equal(_tenant.Id, result.Results.TenantId);
        Received.InOrder(() =>
        {
            _identityProvider.SetUsersEnabledAsync(
                Arg.Is<IReadOnlyList<string>>(ids => ids.SequenceEqual(new[] { AdminIdentityId })), false, Arg.Any<CancellationToken>());
            _unitOfWork.SaveChangesAsync(Arg.Any<CancellationToken>());
        });
        Assert.False(_tenant.IsActive);
        Assert.False(_admin.IsActive);
    }

    [Fact]
    public async Task Handle_TenantWithoutUsers_OnlyMarksTenantInactive()
    {
        _userRepository.ListByTenantAsync(_tenant.Id, Arg.Any<CancellationToken>()).Returns([]);

        await _handler.Handle(new DeleteTenantCommand(_tenant.Id), CancellationToken.None);

        await _identityProvider.DidNotReceiveWithAnyArgs().SetUsersEnabledAsync(default!, default, default);
        Assert.False(_tenant.IsActive);
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_UnknownTenant_ThrowsNotFound()
    {
        var exception = await Assert.ThrowsAsync<NotFoundException>(() =>
            _handler.Handle(new DeleteTenantCommand(Guid.CreateVersion7()), CancellationToken.None));

        Assert.Equal(ErrorCode.TenantNotFound, exception.Code);
        await _unitOfWork.DidNotReceiveWithAnyArgs().SaveChangesAsync(default);
    }

    [Fact]
    public async Task Handle_AlreadyInactiveTenant_ThrowsConflictWithoutTouchingKeycloak()
    {
        _tenant.IsActive = false;

        var exception = await Assert.ThrowsAsync<ConflictException>(() =>
            _handler.Handle(new DeleteTenantCommand(_tenant.Id), CancellationToken.None));

        Assert.Equal(ErrorCode.TenantAlreadyInactive, exception.Code);
        await _identityProvider.DidNotReceiveWithAnyArgs().SetUsersEnabledAsync(default!, default, default);
        await _unitOfWork.DidNotReceiveWithAnyArgs().SaveChangesAsync(default);
    }

    [Fact]
    public async Task Handle_KeycloakFails_PropagatesWithoutSaving()
    {
        _identityProvider.SetUsersEnabledAsync(Arg.Any<IReadOnlyList<string>>(), false, Arg.Any<CancellationToken>())
            .ThrowsAsync(new HttpRequestException("keycloak down"));

        await Assert.ThrowsAsync<HttpRequestException>(() => _handler.Handle(new DeleteTenantCommand(_tenant.Id), CancellationToken.None));

        await _unitOfWork.DidNotReceiveWithAnyArgs().SaveChangesAsync(default);
        Assert.True(_tenant.IsActive);
    }

    [Fact]
    public async Task Handle_DatabaseFails_ReenablesUsersAndRethrows()
    {
        using var cancellation = new CancellationTokenSource();
        _unitOfWork.SaveChangesAsync(Arg.Any<CancellationToken>()).ThrowsAsync(new OperationCanceledException(cancellation.Token));

        await Assert.ThrowsAsync<OperationCanceledException>(() => _handler.Handle(new DeleteTenantCommand(_tenant.Id), cancellation.Token));

        await _identityProvider.Received(1).SetUsersEnabledAsync(
            Arg.Is<IReadOnlyList<string>>(ids => ids.SequenceEqual(new[] { AdminIdentityId })), true, CancellationToken.None);
    }

    [Fact]
    public async Task Handle_UserActiveInAnotherTenant_KeepsTheAccountEnabled()
    {
        _userRepository.ListIdentitiesActiveInOtherTenantsAsync(
                _tenant.Id, Arg.Is<IReadOnlyList<string>>(ids => ids.SequenceEqual(new[] { AdminIdentityId })), Arg.Any<CancellationToken>())
            .Returns([AdminIdentityId]);

        await _handler.Handle(new DeleteTenantCommand(_tenant.Id), CancellationToken.None);

        await _identityProvider.DidNotReceiveWithAnyArgs().SetUsersEnabledAsync(default!, default, default);
        Assert.False(_tenant.IsActive);
        Assert.False(_admin.IsActive);
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }
}
