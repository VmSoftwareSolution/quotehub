using NSubstitute;
using NSubstitute.ExceptionExtensions;
using QuoteHub.Application.Features.Tenants.CreateTenant.Commands;
using QuoteHub.Application.Interfaces;
using QuoteHub.Domain.Entities;
using QuoteHub.Domain.Enums;
using QuoteHub.Domain.Exceptions;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Tests.Features.Tenants.CreateTenant;

public class CreateTenantCommandHandlerTests
{
    private const string IdentityId = "6b0f8a52-3c1e-4c7a-9d3e-2f1a0b9c8d7e";

    private readonly ITenantRepository _tenantRepository = Substitute.For<ITenantRepository>();
    private readonly ITenantUserRepository _userRepository = Substitute.For<ITenantUserRepository>();
    private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();
    private readonly IIdentityProvider _identityProvider = Substitute.For<IIdentityProvider>();
    private readonly CreateTenantCommandHandler _handler;

    public CreateTenantCommandHandlerTests()
    {
        _identityProvider.ProvisionUserAsync(Arg.Any<NewIdentityUser>(), Arg.Any<CancellationToken>())
            .Returns(new ProvisionedIdentity(IdentityId, IsNew: true, WasDisabled: false));

        _handler = new CreateTenantCommandHandler(
            _tenantRepository,
            _userRepository,
            _unitOfWork,
            _identityProvider,
            TimeProvider.System);
    }

    [Fact]
    public async Task Handle_Juridica_PersistsTenantAndInitialAdmin()
    {
        var result = await _handler.Handle(CreateTenantCommands.Juridica(), CancellationToken.None);

        Assert.Equal(Message.TenantCreated, result.Message);
        _tenantRepository.Received(1).Add(Arg.Is<TenantEntity>(t =>
            t.Id == result.Results.TenantId && t.PersonType == PersonType.Juridica && t.IsActive));
        _userRepository.Received(1).Add(Arg.Is<TenantUserEntity>(u =>
            u.Id == result.Results.AdminUserId
            && u.TenantId == result.Results.TenantId
            && u.Role == UserRole.Admin
            && u.MustChangePassword
            && u.IdentityId == IdentityId));
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_Juridica_ProvisionsIdentityWithTemporaryPassword()
    {
        var command = CreateTenantCommands.Juridica();

        var result = await _handler.Handle(command, CancellationToken.None);

        Assert.False(result.Results.AdminHasExistingAccount);
        await _identityProvider.Received(1).ProvisionUserAsync(
            Arg.Is<NewIdentityUser>(u =>
                u.Email == "carlos@acme.co"
                && u.FullName == "Carlos Gómez"
                && u.TemporaryPassword == command.Tenant.Admin.TemporaryPassword
                && u.Role == UserRole.Admin),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_Natural_UsesTenantIdentificationForAdmin()
    {
        await _handler.Handle(CreateTenantCommands.Natural(), CancellationToken.None);

        _userRepository.Received(1).Add(Arg.Is<TenantUserEntity>(u => u.DocumentNumber == "1020304050" && u.FullName == "Ana Pérez"));
    }

    [Fact]
    public async Task Handle_DuplicatedDocument_ThrowsConflictWithoutTouchingIdentityProvider()
    {
        _tenantRepository.ExistsByDocumentAsync(DocumentType.NIT, "800197268", Arg.Any<CancellationToken>()).Returns(true);

        var exception = await Assert.ThrowsAsync<ConflictException>(() => _handler.Handle(CreateTenantCommands.Juridica(), CancellationToken.None));

        Assert.Equal(ErrorCode.TenantDocumentAlreadyRegistered, exception.Code);
        await _identityProvider.DidNotReceiveWithAnyArgs().ProvisionUserAsync(default!, default);
        await _unitOfWork.DidNotReceiveWithAnyArgs().SaveChangesAsync(default);
    }

    [Fact]
    public async Task Handle_EmailTakenInIdentityProvider_PropagatesConflictWithoutPersisting()
    {
        _identityProvider.ProvisionUserAsync(Arg.Any<NewIdentityUser>(), Arg.Any<CancellationToken>())
            .ThrowsAsync(new ConflictException(ErrorCode.UserEmailAlreadyRegistered, Message.UserEmailAlreadyRegistered));

        await Assert.ThrowsAsync<ConflictException>(() => _handler.Handle(CreateTenantCommands.Juridica(), CancellationToken.None));

        _tenantRepository.DidNotReceiveWithAnyArgs().Add(default!);
        await _unitOfWork.DidNotReceiveWithAnyArgs().SaveChangesAsync(default);
    }

    [Fact]
    public async Task Handle_IdentityProviderFails_PropagatesWithoutPersisting()
    {
        _identityProvider.ProvisionUserAsync(Arg.Any<NewIdentityUser>(), Arg.Any<CancellationToken>())
            .ThrowsAsync(new HttpRequestException("keycloak down"));

        await Assert.ThrowsAsync<HttpRequestException>(() => _handler.Handle(CreateTenantCommands.Juridica(), CancellationToken.None));

        await _unitOfWork.DidNotReceiveWithAnyArgs().SaveChangesAsync(default);
    }

    [Fact]
    public async Task Handle_DatabaseFails_DeletesIdentityAndRethrows()
    {
        _unitOfWork.SaveChangesAsync(Arg.Any<CancellationToken>()).ThrowsAsync(new TimeoutException("db down"));

        await Assert.ThrowsAsync<TimeoutException>(() => _handler.Handle(CreateTenantCommands.Juridica(), CancellationToken.None));

        await _identityProvider.Received(1).DeleteUserAsync(IdentityId, CancellationToken.None);
    }

    [Fact]
    public async Task Handle_RequestCancelledWhileSaving_StillDeletesIdentity()
    {
        using var cancellation = new CancellationTokenSource();
        _unitOfWork.SaveChangesAsync(Arg.Any<CancellationToken>()).ThrowsAsync(new OperationCanceledException(cancellation.Token));

        await Assert.ThrowsAsync<OperationCanceledException>(() => _handler.Handle(CreateTenantCommands.Juridica(), cancellation.Token));

        await _identityProvider.Received(1).DeleteUserAsync(IdentityId, CancellationToken.None);
    }

    [Fact]
    public async Task Handle_ConflictOnSave_DeletesIdentityAndPropagatesConflict()
    {
        _unitOfWork.SaveChangesAsync(Arg.Any<CancellationToken>())
            .ThrowsAsync(new ConflictException(ErrorCode.TenantDocumentAlreadyRegistered, Message.TenantDocumentAlreadyRegistered));

        var exception = await Assert.ThrowsAsync<ConflictException>(() => _handler.Handle(CreateTenantCommands.Juridica(), CancellationToken.None));

        Assert.Equal(ErrorCode.TenantDocumentAlreadyRegistered, exception.Code);
        await _identityProvider.Received(1).DeleteUserAsync(IdentityId, CancellationToken.None);
    }

    [Fact]
    public async Task Handle_AdminAlreadyHasAccount_LinksItWithoutPendingPasswordChange()
    {
        _identityProvider.ProvisionUserAsync(Arg.Any<NewIdentityUser>(), Arg.Any<CancellationToken>())
            .Returns(new ProvisionedIdentity(IdentityId, IsNew: false, WasDisabled: false));

        var result = await _handler.Handle(CreateTenantCommands.Juridica(), CancellationToken.None);

        Assert.True(result.Results.AdminHasExistingAccount);
        _userRepository.Received(1).Add(Arg.Is<TenantUserEntity>(u =>
            u.IdentityId == IdentityId && u.TenantId == result.Results.TenantId && !u.MustChangePassword));
    }

    [Fact]
    public async Task Handle_DatabaseFailsWithExistingAccount_KeepsTheAccount()
    {
        _identityProvider.ProvisionUserAsync(Arg.Any<NewIdentityUser>(), Arg.Any<CancellationToken>())
            .Returns(new ProvisionedIdentity(IdentityId, IsNew: false, WasDisabled: false));
        _unitOfWork.SaveChangesAsync(Arg.Any<CancellationToken>()).ThrowsAsync(new TimeoutException("db down"));

        await Assert.ThrowsAsync<TimeoutException>(() => _handler.Handle(CreateTenantCommands.Juridica(), CancellationToken.None));

        await _identityProvider.DidNotReceiveWithAnyArgs().DeleteUserAsync(default!, default);
        await _identityProvider.DidNotReceiveWithAnyArgs().SetUsersEnabledAsync(default!, default, default);
    }

    [Fact]
    public async Task Handle_DatabaseFailsAfterReenablingAccount_DisablesItAgain()
    {
        _identityProvider.ProvisionUserAsync(Arg.Any<NewIdentityUser>(), Arg.Any<CancellationToken>())
            .Returns(new ProvisionedIdentity(IdentityId, IsNew: false, WasDisabled: true));
        _unitOfWork.SaveChangesAsync(Arg.Any<CancellationToken>()).ThrowsAsync(new TimeoutException("db down"));

        await Assert.ThrowsAsync<TimeoutException>(() => _handler.Handle(CreateTenantCommands.Juridica(), CancellationToken.None));

        await _identityProvider.Received(1).SetUsersEnabledAsync(
            Arg.Is<IReadOnlyList<string>>(ids => ids.SequenceEqual(new[] { IdentityId })), false, CancellationToken.None);
        await _identityProvider.DidNotReceiveWithAnyArgs().DeleteUserAsync(default!, default);
    }
}
