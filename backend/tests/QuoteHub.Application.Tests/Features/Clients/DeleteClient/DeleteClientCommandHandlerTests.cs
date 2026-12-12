using NSubstitute;
using QuoteHub.Application.Features.Clients.DeleteClient.Commands;
using QuoteHub.Application.Interfaces;
using QuoteHub.Domain.Entities;
using QuoteHub.Domain.Exceptions;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Tests.Features.Clients.DeleteClient;

public class DeleteClientCommandHandlerTests
{
    private readonly IClientRepository _clientRepository = Substitute.For<IClientRepository>();
    private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();
    private readonly ClientEntity _client = ClientEntities.Acme();
    private readonly DeleteClientCommandHandler _handler;

    public DeleteClientCommandHandlerTests()
    {
        _clientRepository.FindByIdAsync(_client.TenantId, _client.Id, Arg.Any<CancellationToken>()).Returns(_client);
        _handler = new DeleteClientCommandHandler(_clientRepository, _unitOfWork);
    }

    private DeleteClientCommand Command() => new(_client.TenantId, _client.Id);

    [Fact]
    public async Task Handle_ActiveClient_MarksItInactiveKeepingItsData()
    {
        var result = await _handler.Handle(Command(), CancellationToken.None);

        Assert.Equal(Message.ClientDeleted, result.Message);
        Assert.Equal(_client.Id, result.Results.ClientId);
        Assert.False(_client.IsActive);
        Assert.Equal(ClientEntities.Nit, _client.DocumentNumber);
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_AlreadyInactiveClient_ThrowsConflictWithoutSaving()
    {
        _client.IsActive = false;

        var exception = await Assert.ThrowsAsync<ConflictException>(() => _handler.Handle(Command(), CancellationToken.None));

        Assert.Equal(ErrorCode.ClientAlreadyInactive, exception.Code);
        await _unitOfWork.DidNotReceiveWithAnyArgs().SaveChangesAsync(default);
    }

    [Fact]
    public async Task Handle_ClientOfAnotherTenant_ThrowsNotFound()
    {
        var exception = await Assert.ThrowsAsync<NotFoundException>(() =>
            _handler.Handle(Command() with { TenantId = Guid.CreateVersion7() }, CancellationToken.None));

        Assert.Equal(ErrorCode.ClientNotFound, exception.Code);
        await _unitOfWork.DidNotReceiveWithAnyArgs().SaveChangesAsync(default);
    }
}
