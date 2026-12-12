using NSubstitute;
using QuoteHub.Application.Features.Users.RegisterSignIn.Commands;
using QuoteHub.Application.Interfaces;
using QuoteHub.Application.Tests.Features.Tenants;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Tests.Features.Users.RegisterSignIn;

public class RegisterSignInCommandHandlerTests
{
    private const string IdentityId = "6b0f8a52-3c1e-4c7a-9d3e-2f1a0b9c8d7e";

    private readonly ITenantUserRepository _userRepository = Substitute.For<ITenantUserRepository>();
    private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();
    private readonly RegisterSignInCommandHandler _handler;

    public RegisterSignInCommandHandlerTests()
    {
        _handler = new RegisterSignInCommandHandler(_userRepository, _unitOfWork);
    }

    [Fact]
    public async Task Handle_FirstSignInAfterTemporaryPassword_MarksEveryMembershipAsChanged()
    {
        var acme = TenantEntities.Admin(TenantEntities.Acme(), IdentityId);
        var globex = TenantEntities.Admin(TenantEntities.Acme(), IdentityId);
        _userRepository.ListPendingPasswordChangeAsync(IdentityId, Arg.Any<CancellationToken>()).Returns([acme, globex]);

        var result = await _handler.Handle(new RegisterSignInCommand(IdentityId), CancellationToken.None);

        Assert.Equal(Message.SignInRegistered, result.Message);
        Assert.True(result.Results.PasswordChangeRegistered);
        Assert.False(acme.MustChangePassword);
        Assert.False(globex.MustChangePassword);
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_LaterSignIn_DoesNotWrite()
    {
        _userRepository.ListPendingPasswordChangeAsync(IdentityId, Arg.Any<CancellationToken>()).Returns([]);

        var result = await _handler.Handle(new RegisterSignInCommand(IdentityId), CancellationToken.None);

        Assert.False(result.Results.PasswordChangeRegistered);
        await _unitOfWork.DidNotReceiveWithAnyArgs().SaveChangesAsync(default);
    }
}
