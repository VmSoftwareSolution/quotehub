using NSubstitute;
using NSubstitute.ExceptionExtensions;
using QuoteHub.Application.Features.Users.UpdateUser.Commands;
using QuoteHub.Application.Features.Users.UpdateUser.Dtos;
using QuoteHub.Application.Interfaces;
using QuoteHub.Domain.Entities;
using QuoteHub.Domain.Enums;
using QuoteHub.Domain.Exceptions;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Tests.Features.Users.UpdateUser;

public class UpdateUserCommandHandlerTests
{
    private const string UserIdentityId = "1d6f0c3a-8b2e-4f5a-9c7d-3e2b1a0f9e8d";
    private const string AdminIdentityId = "6b0f8a52-3c1e-4c7a-9d3e-2f1a0b9c8d7e";

    private readonly ITenantUserRepository _userRepository = Substitute.For<ITenantUserRepository>();
    private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();
    private readonly IIdentityProvider _identityProvider = Substitute.For<IIdentityProvider>();
    private readonly TenantUserEntity _user = TenantUserEntities.Vendedor(UserIdentityId);
    private readonly UpdateUserCommandHandler _handler;

    public UpdateUserCommandHandlerTests()
    {
        _userRepository.FindByIdAsync(_user.TenantId, _user.Id, Arg.Any<CancellationToken>()).Returns(_user);
        _userRepository.ListIdentitiesActiveInOtherTenantsAsync(_user.TenantId, Arg.Any<IReadOnlyList<string>>(), Arg.Any<CancellationToken>())
            .Returns([]);

        _handler = new UpdateUserCommandHandler(_userRepository, _unitOfWork, _identityProvider);
    }

    private UpdateUserCommand Command(string actorIdentityId = AdminIdentityId, UserRole role = UserRole.Supervisor, bool isActive = true) =>
        new(_user.TenantId, _user.Id, actorIdentityId, new UpdateUserRequestDto
        {
            DocumentNumber = " 1098765432 ",
            FullName = " Laura Díaz Rojas ",
            Role = role,
            IsActive = isActive,
        });

    [Fact]
    public async Task Handle_DataAndRoleChange_UpdatesMembershipWithoutTouchingKeycloak()
    {
        var result = await _handler.Handle(Command(), CancellationToken.None);

        Assert.Equal(Message.UserUpdated, result.Message);
        Assert.Equal("1098765432", _user.DocumentNumber);
        Assert.Equal("Laura Díaz Rojas", _user.FullName);
        Assert.Equal(UserRole.Supervisor, _user.Role);
        await _identityProvider.DidNotReceiveWithAnyArgs().SetUsersEnabledAsync(default!, default, default);
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_Deactivation_DisablesAccountInKeycloakThenSaves()
    {
        await _handler.Handle(Command(isActive: false), CancellationToken.None);

        Assert.False(_user.IsActive);
        Received.InOrder(() =>
        {
            _identityProvider.SetUsersEnabledAsync(
                Arg.Is<IReadOnlyList<string>>(ids => ids.SequenceEqual(new[] { UserIdentityId })), false, Arg.Any<CancellationToken>());
            _unitOfWork.SaveChangesAsync(Arg.Any<CancellationToken>());
        });
    }

    [Fact]
    public async Task Handle_Reactivation_EnablesAccountInKeycloak()
    {
        _user.IsActive = false;

        await _handler.Handle(Command(isActive: true), CancellationToken.None);

        Assert.True(_user.IsActive);
        await _identityProvider.Received(1).SetUsersEnabledAsync(
            Arg.Is<IReadOnlyList<string>>(ids => ids.SequenceEqual(new[] { UserIdentityId })), true, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_DeactivationOfPersonActiveInAnotherTenant_KeepsTheAccountEnabled()
    {
        _userRepository.ListIdentitiesActiveInOtherTenantsAsync(_user.TenantId, Arg.Any<IReadOnlyList<string>>(), Arg.Any<CancellationToken>())
            .Returns([UserIdentityId]);

        await _handler.Handle(Command(isActive: false), CancellationToken.None);

        Assert.False(_user.IsActive);
        await _identityProvider.DidNotReceiveWithAnyArgs().SetUsersEnabledAsync(default!, default, default);
    }

    [Fact]
    public async Task Handle_AdminChangingOwnRole_ThrowsConflict()
    {
        var exception = await Assert.ThrowsAsync<ConflictException>(() =>
            _handler.Handle(Command(actorIdentityId: UserIdentityId, role: UserRole.Admin), CancellationToken.None));

        Assert.Equal(ErrorCode.UserCannotChangeOwnAccess, exception.Code);
        await _unitOfWork.DidNotReceiveWithAnyArgs().SaveChangesAsync(default);
    }

    [Fact]
    public async Task Handle_AdminDeactivatingItself_ThrowsConflict()
    {
        var exception = await Assert.ThrowsAsync<ConflictException>(() =>
            _handler.Handle(Command(actorIdentityId: UserIdentityId, role: UserRole.Vendedor, isActive: false), CancellationToken.None));

        Assert.Equal(ErrorCode.UserCannotChangeOwnAccess, exception.Code);
        await _identityProvider.DidNotReceiveWithAnyArgs().SetUsersEnabledAsync(default!, default, default);
    }

    [Fact]
    public async Task Handle_AdminEditingOwnData_IsAllowed()
    {
        await _handler.Handle(Command(actorIdentityId: UserIdentityId, role: UserRole.Vendedor), CancellationToken.None);

        Assert.Equal("Laura Díaz Rojas", _user.FullName);
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_UnknownUser_ThrowsNotFound()
    {
        var command = Command() with { UserId = Guid.CreateVersion7() };

        var exception = await Assert.ThrowsAsync<NotFoundException>(() => _handler.Handle(command, CancellationToken.None));

        Assert.Equal(ErrorCode.UserNotFound, exception.Code);
    }

    [Fact]
    public async Task Handle_DatabaseFailsAfterDeactivation_ReenablesAccountAndRethrows()
    {
        _unitOfWork.SaveChangesAsync(Arg.Any<CancellationToken>()).ThrowsAsync(new TimeoutException("db down"));

        await Assert.ThrowsAsync<TimeoutException>(() => _handler.Handle(Command(isActive: false), CancellationToken.None));

        await _identityProvider.Received(1).SetUsersEnabledAsync(
            Arg.Is<IReadOnlyList<string>>(ids => ids.SequenceEqual(new[] { UserIdentityId })), true, CancellationToken.None);
    }
}
