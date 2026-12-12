using NSubstitute;
using QuoteHub.Application.Features.Clients.UpdateClient.Commands;
using QuoteHub.Application.Interfaces;
using QuoteHub.Domain.Entities;
using QuoteHub.Domain.Enums;
using QuoteHub.Domain.Exceptions;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Tests.Features.Clients.UpdateClient;

public class UpdateClientCommandHandlerTests
{
    private readonly IClientRepository _clientRepository = Substitute.For<IClientRepository>();
    private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();
    private readonly ClientEntity _client = ClientEntities.Acme();
    private readonly UpdateClientCommandHandler _handler;

    public UpdateClientCommandHandlerTests()
    {
        _clientRepository.FindByIdAsync(_client.TenantId, _client.Id, Arg.Any<CancellationToken>()).Returns(_client);
        _handler = new UpdateClientCommandHandler(_clientRepository, _unitOfWork);
    }

    private UpdateClientCommand Command() => UpdateClientCommands.Cc(_client.TenantId, _client.Id);

    [Fact]
    public async Task Handle_ValidChanges_AppliesThemNormalizedAndSaves()
    {
        var result = await _handler.Handle(Command(), CancellationToken.None);

        Assert.Equal(Message.ClientUpdated, result.Message);
        Assert.Equal(_client.Id, result.Results.ClientId);
        Assert.Equal("Acme Colombia", _client.Name);
        Assert.Equal(DocumentType.CC, _client.DocumentType);
        Assert.Equal("79111222", _client.DocumentNumber);
        Assert.Null(_client.VerificationDigit);
        Assert.Equal("Avenida 68 # 1-50", _client.Address);
        Assert.Equal("Cali", _client.City);
        Assert.Null(_client.ContactName);
        Assert.Equal("pagos@acme.co", _client.ContactEmail);
        Assert.Equal("6015550000", _client.ContactPhone);
        Assert.Equal(ClientEntities.CreatedAt, _client.CreatedAt);
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_InactiveClientWithIsActiveTrue_ReactivatesIt()
    {
        _client.IsActive = false;

        await _handler.Handle(Command(), CancellationToken.None);

        Assert.True(_client.IsActive);
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_IsActiveFalse_DeactivatesIt()
    {
        await _handler.Handle(Command() with { Client = Command().Client with { IsActive = false } }, CancellationToken.None);

        Assert.False(_client.IsActive);
    }

    [Fact]
    public async Task Handle_ChecksTheNewDocumentAgainstOtherClients()
    {
        await _handler.Handle(Command(), CancellationToken.None);

        await _clientRepository.Received(1).IsDocumentTakenAsync(
            Arg.Is<ClientEntity>(c => c.Id == _client.Id && c.DocumentNumber == "79111222"), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_DocumentUsedByAnotherClient_ThrowsConflictWithoutSaving()
    {
        _clientRepository.IsDocumentTakenAsync(_client, Arg.Any<CancellationToken>()).Returns(true);

        var exception = await Assert.ThrowsAsync<ConflictException>(() => _handler.Handle(Command(), CancellationToken.None));

        Assert.Equal(ErrorCode.ClientDocumentAlreadyRegistered, exception.Code);
        await _unitOfWork.DidNotReceiveWithAnyArgs().SaveChangesAsync(default);
    }

    [Fact]
    public async Task Handle_UnknownClient_ThrowsNotFound()
    {
        var exception = await Assert.ThrowsAsync<NotFoundException>(() =>
            _handler.Handle(Command() with { ClientId = Guid.CreateVersion7() }, CancellationToken.None));

        Assert.Equal(ErrorCode.ClientNotFound, exception.Code);
        await _unitOfWork.DidNotReceiveWithAnyArgs().SaveChangesAsync(default);
    }

    [Fact]
    public async Task Handle_ClientOfAnotherTenant_ThrowsNotFound()
    {
        var exception = await Assert.ThrowsAsync<NotFoundException>(() =>
            _handler.Handle(Command() with { TenantId = Guid.CreateVersion7() }, CancellationToken.None));

        Assert.Equal(ErrorCode.ClientNotFound, exception.Code);
    }
}
