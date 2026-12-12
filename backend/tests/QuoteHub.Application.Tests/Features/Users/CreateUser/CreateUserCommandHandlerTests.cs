using NSubstitute;
using NSubstitute.ExceptionExtensions;
using QuoteHub.Application.Features.Users.CreateUser.Commands;
using QuoteHub.Application.Interfaces;
using QuoteHub.Domain.Entities;
using QuoteHub.Domain.Enums;
using QuoteHub.Domain.Exceptions;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Tests.Features.Users.CreateUser;

public class CreateUserCommandHandlerTests
{
    private const string IdentityId = "1d6f0c3a-8b2e-4f5a-9c7d-3e2b1a0f9e8d";

    private readonly ITenantUserRepository _userRepository = Substitute.For<ITenantUserRepository>();
    private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();
    private readonly IIdentityProvider _identityProvider = Substitute.For<IIdentityProvider>();
    private readonly CreateUserCommandHandler _handler;

    public CreateUserCommandHandlerTests()
    {
        _identityProvider.ProvisionUserAsync(Arg.Any<NewIdentityUser>(), Arg.Any<CancellationToken>())
            .Returns(new ProvisionedIdentity(IdentityId, IsNew: true, WasDisabled: false));

        _handler = new CreateUserCommandHandler(_userRepository, _unitOfWork, _identityProvider, TimeProvider.System);
    }

    [Fact]
    public async Task Handle_NewPerson_ProvisionsAccountAndPersistsMembershipWithRole()
    {
        var result = await _handler.Handle(CreateUserCommands.Vendedor(), CancellationToken.None);

        Assert.Equal(Message.UserCreated, result.Message);
        Assert.False(result.Results.HasExistingAccount);
        await _identityProvider.Received(1).ProvisionUserAsync(
            Arg.Is<NewIdentityUser>(u =>
                u.Email == "laura@acme.co" && u.FullName == "Laura Díaz" && u.TemporaryPassword == "Temporal123*" && u.Role == UserRole.Vendedor),
            Arg.Any<CancellationToken>());
        _userRepository.Received(1).Add(Arg.Is<TenantUserEntity>(u =>
            u.Id == result.Results.UserId
            && u.TenantId == TenantUserEntities.TenantId
            && u.IdentityId == IdentityId
            && u.Role == UserRole.Vendedor
            && u.MustChangePassword
            && u.IsActive));
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_PersonWithExistingAccount_LinksItWithoutPendingPasswordChange()
    {
        _identityProvider.ProvisionUserAsync(Arg.Any<NewIdentityUser>(), Arg.Any<CancellationToken>())
            .Returns(new ProvisionedIdentity(IdentityId, IsNew: false, WasDisabled: false));

        var result = await _handler.Handle(CreateUserCommands.Vendedor(), CancellationToken.None);

        Assert.True(result.Results.HasExistingAccount);
        _userRepository.Received(1).Add(Arg.Is<TenantUserEntity>(u => !u.MustChangePassword));
    }

    [Fact]
    public async Task Handle_PersonAlreadyActiveInTenant_ThrowsConflictWithoutTouchingKeycloak()
    {
        _userRepository.FindByEmailAsync(TenantUserEntities.TenantId, "laura@acme.co", Arg.Any<CancellationToken>())
            .Returns(TenantUserEntities.Vendedor(IdentityId));

        var exception = await Assert.ThrowsAsync<ConflictException>(() => _handler.Handle(CreateUserCommands.Vendedor(), CancellationToken.None));

        Assert.Equal(ErrorCode.UserAlreadyInTenant, exception.Code);
        await _identityProvider.DidNotReceiveWithAnyArgs().ProvisionUserAsync(default!, default);
        await _unitOfWork.DidNotReceiveWithAnyArgs().SaveChangesAsync(default);
    }

    [Fact]
    public async Task Handle_PersonInactiveInTenant_ThrowsConflictAskingToReactivate()
    {
        var inactive = TenantUserEntities.Vendedor(IdentityId);
        inactive.IsActive = false;
        _userRepository.FindByEmailAsync(TenantUserEntities.TenantId, "laura@acme.co", Arg.Any<CancellationToken>()).Returns(inactive);

        var exception = await Assert.ThrowsAsync<ConflictException>(() => _handler.Handle(CreateUserCommands.Vendedor(), CancellationToken.None));

        Assert.Equal(ErrorCode.UserInactiveInTenant, exception.Code);
        await _identityProvider.DidNotReceiveWithAnyArgs().ProvisionUserAsync(default!, default);
    }

    [Fact]
    public async Task Handle_IdentityProviderFails_PropagatesWithoutPersisting()
    {
        _identityProvider.ProvisionUserAsync(Arg.Any<NewIdentityUser>(), Arg.Any<CancellationToken>())
            .ThrowsAsync(new HttpRequestException("keycloak down"));

        await Assert.ThrowsAsync<HttpRequestException>(() => _handler.Handle(CreateUserCommands.Vendedor(), CancellationToken.None));

        _userRepository.DidNotReceiveWithAnyArgs().Add(default!);
        await _unitOfWork.DidNotReceiveWithAnyArgs().SaveChangesAsync(default);
    }

    [Fact]
    public async Task Handle_DatabaseFailsForNewAccount_DeletesTheAccountAndRethrows()
    {
        _unitOfWork.SaveChangesAsync(Arg.Any<CancellationToken>()).ThrowsAsync(new TimeoutException("db down"));

        await Assert.ThrowsAsync<TimeoutException>(() => _handler.Handle(CreateUserCommands.Vendedor(), CancellationToken.None));

        await _identityProvider.Received(1).DeleteUserAsync(IdentityId, CancellationToken.None);
    }

    [Fact]
    public async Task Handle_DatabaseFailsForReenabledAccount_DisablesItAgainAndRethrows()
    {
        _identityProvider.ProvisionUserAsync(Arg.Any<NewIdentityUser>(), Arg.Any<CancellationToken>())
            .Returns(new ProvisionedIdentity(IdentityId, IsNew: false, WasDisabled: true));
        _unitOfWork.SaveChangesAsync(Arg.Any<CancellationToken>()).ThrowsAsync(new TimeoutException("db down"));

        await Assert.ThrowsAsync<TimeoutException>(() => _handler.Handle(CreateUserCommands.Vendedor(), CancellationToken.None));

        await _identityProvider.DidNotReceiveWithAnyArgs().DeleteUserAsync(default!, default);
        await _identityProvider.Received(1).SetUsersEnabledAsync(
            Arg.Is<IReadOnlyList<string>>(ids => ids.SequenceEqual(new[] { IdentityId })), false, CancellationToken.None);
    }

    [Fact]
    public async Task Handle_DatabaseFailsForExistingEnabledAccount_LeavesTheAccountUntouched()
    {
        _identityProvider.ProvisionUserAsync(Arg.Any<NewIdentityUser>(), Arg.Any<CancellationToken>())
            .Returns(new ProvisionedIdentity(IdentityId, IsNew: false, WasDisabled: false));
        _unitOfWork.SaveChangesAsync(Arg.Any<CancellationToken>()).ThrowsAsync(new TimeoutException("db down"));

        await Assert.ThrowsAsync<TimeoutException>(() => _handler.Handle(CreateUserCommands.Vendedor(), CancellationToken.None));

        await _identityProvider.DidNotReceiveWithAnyArgs().DeleteUserAsync(default!, default);
        await _identityProvider.DidNotReceiveWithAnyArgs().SetUsersEnabledAsync(default!, default, default);
    }
}
