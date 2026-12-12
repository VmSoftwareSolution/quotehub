using NSubstitute;
using NSubstitute.ExceptionExtensions;
using QuoteHub.Application.Features.Users.DeleteUser.Commands;
using QuoteHub.Application.Interfaces;
using QuoteHub.Domain.Entities;
using QuoteHub.Domain.Exceptions;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Tests.Features.Users.DeleteUser;

public class DeleteUserCommandHandlerTests
{
    private const string UserIdentityId = "1d6f0c3a-8b2e-4f5a-9c7d-3e2b1a0f9e8d";
    private const string AdminIdentityId = "6b0f8a52-3c1e-4c7a-9d3e-2f1a0b9c8d7e";

    private readonly ITenantUserRepository _userRepository = Substitute.For<ITenantUserRepository>();
    private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();
    private readonly IIdentityProvider _identityProvider = Substitute.For<IIdentityProvider>();
    private readonly TenantUserEntity _user = TenantUserEntities.Vendedor(UserIdentityId);
    private readonly DeleteUserCommandHandler _handler;

    public DeleteUserCommandHandlerTests()
    {
        _userRepository.FindByIdAsync(_user.TenantId, _user.Id, Arg.Any<CancellationToken>()).Returns(_user);
        _userRepository.ListIdentitiesActiveInOtherTenantsAsync(_user.TenantId, Arg.Any<IReadOnlyList<string>>(), Arg.Any<CancellationToken>())
            .Returns([]);

        _handler = new DeleteUserCommandHandler(_userRepository, _unitOfWork, _identityProvider);
    }

    private DeleteUserCommand Command(string actorIdentityId = AdminIdentityId) => new(_user.TenantId, _user.Id, actorIdentityId);

    [Fact]
    public async Task Handle_ActiveUser_DisablesAccountThenMarksMembershipInactive()
    {
        var result = await _handler.Handle(Command(), CancellationToken.None);

        Assert.Equal(Message.UserDeleted, result.Message);
        Assert.Equal(_user.Id, result.Results.UserId);
        Assert.False(_user.IsActive);
        Received.InOrder(() =>
        {
            _identityProvider.SetUsersEnabledAsync(
                Arg.Is<IReadOnlyList<string>>(ids => ids.SequenceEqual(new[] { UserIdentityId })), false, Arg.Any<CancellationToken>());
            _unitOfWork.SaveChangesAsync(Arg.Any<CancellationToken>());
        });
    }

    [Fact]
    public async Task Handle_PersonActiveInAnotherTenant_OnlyMarksThisMembershipInactive()
    {
        _userRepository.ListIdentitiesActiveInOtherTenantsAsync(_user.TenantId, Arg.Any<IReadOnlyList<string>>(), Arg.Any<CancellationToken>())
            .Returns([UserIdentityId]);

        await _handler.Handle(Command(), CancellationToken.None);

        Assert.False(_user.IsActive);
        await _identityProvider.DidNotReceiveWithAnyArgs().SetUsersEnabledAsync(default!, default, default);
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_AdminDeletingItself_ThrowsConflictWithoutChanges()
    {
        var exception = await Assert.ThrowsAsync<ConflictException>(() => _handler.Handle(Command(UserIdentityId), CancellationToken.None));

        Assert.Equal(ErrorCode.UserCannotChangeOwnAccess, exception.Code);
        Assert.True(_user.IsActive);
        await _identityProvider.DidNotReceiveWithAnyArgs().SetUsersEnabledAsync(default!, default, default);
    }

    [Fact]
    public async Task Handle_AlreadyInactiveUser_ThrowsConflict()
    {
        _user.IsActive = false;

        var exception = await Assert.ThrowsAsync<ConflictException>(() => _handler.Handle(Command(), CancellationToken.None));

        Assert.Equal(ErrorCode.UserAlreadyInactive, exception.Code);
        await _unitOfWork.DidNotReceiveWithAnyArgs().SaveChangesAsync(default);
    }

    [Fact]
    public async Task Handle_UnknownUser_ThrowsNotFound()
    {
        var exception = await Assert.ThrowsAsync<NotFoundException>(() =>
            _handler.Handle(Command() with { UserId = Guid.CreateVersion7() }, CancellationToken.None));

        Assert.Equal(ErrorCode.UserNotFound, exception.Code);
    }

    [Fact]
    public async Task Handle_KeycloakFails_PropagatesWithoutSaving()
    {
        _identityProvider.SetUsersEnabledAsync(Arg.Any<IReadOnlyList<string>>(), false, Arg.Any<CancellationToken>())
            .ThrowsAsync(new HttpRequestException("keycloak down"));

        await Assert.ThrowsAsync<HttpRequestException>(() => _handler.Handle(Command(), CancellationToken.None));

        Assert.True(_user.IsActive);
        await _unitOfWork.DidNotReceiveWithAnyArgs().SaveChangesAsync(default);
    }

    [Fact]
    public async Task Handle_DatabaseFails_ReenablesAccountAndRethrows()
    {
        _unitOfWork.SaveChangesAsync(Arg.Any<CancellationToken>()).ThrowsAsync(new TimeoutException("db down"));

        await Assert.ThrowsAsync<TimeoutException>(() => _handler.Handle(Command(), CancellationToken.None));

        await _identityProvider.Received(1).SetUsersEnabledAsync(
            Arg.Is<IReadOnlyList<string>>(ids => ids.SequenceEqual(new[] { UserIdentityId })), true, CancellationToken.None);
    }
}
