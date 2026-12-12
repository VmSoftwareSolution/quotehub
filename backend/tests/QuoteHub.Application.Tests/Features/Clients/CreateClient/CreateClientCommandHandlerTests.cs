using NSubstitute;
using QuoteHub.Application.Features.Clients.CreateClient.Commands;
using QuoteHub.Application.Interfaces;
using QuoteHub.Domain.Entities;
using QuoteHub.Domain.Enums;
using QuoteHub.Domain.Exceptions;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Tests.Features.Clients.CreateClient;

public class CreateClientCommandHandlerTests
{
    private readonly IClientRepository _clientRepository = Substitute.For<IClientRepository>();
    private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();
    private readonly TimeProvider _timeProvider = Substitute.For<TimeProvider>();
    private readonly CreateClientCommandHandler _handler;

    public CreateClientCommandHandlerTests()
    {
        _timeProvider.GetUtcNow().Returns(ClientEntities.CreatedAt);
        _handler = new CreateClientCommandHandler(_clientRepository, _unitOfWork, _timeProvider);
    }

    [Fact]
    public async Task Handle_AvailableDocument_PersistsNormalizedActiveClient()
    {
        var result = await _handler.Handle(CreateClientCommands.Nit(), CancellationToken.None);

        Assert.Equal(Message.ClientCreated, result.Message);
        _clientRepository.Received(1).Add(Arg.Is<ClientEntity>(c =>
            c.Id == result.Results.ClientId
            && c.Id.Version == 7
            && c.TenantId == ClientEntities.TenantId
            && c.Name == "Acme S.A.S."
            && c.DocumentType == DocumentType.NIT
            && c.DocumentNumber == ClientEntities.Nit
            && c.VerificationDigit == ClientEntities.NitVerificationDigit
            && c.Address == "Calle 10 # 20-30"
            && c.City == "Bogotá"
            && c.ContactName == "Laura Pérez"
            && c.ContactEmail == "tesoreria@acme.co"
            && c.ContactPhone == null
            && c.IsActive
            && c.CreatedAt == ClientEntities.CreatedAt));
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_CcWithoutContact_LeavesContactEmpty()
    {
        await _handler.Handle(CreateClientCommands.Cc(), CancellationToken.None);

        _clientRepository.Received(1).Add(Arg.Is<ClientEntity>(c =>
            c.DocumentType == DocumentType.CC
            && c.VerificationDigit == null
            && c.ContactName == null
            && c.ContactEmail == null
            && c.ContactPhone == null));
    }

    [Fact]
    public async Task Handle_DocumentAlreadyInTenant_ThrowsConflictWithoutSaving()
    {
        _clientRepository.IsDocumentTakenAsync(Arg.Is<ClientEntity>(c => c.DocumentNumber == ClientEntities.Nit), Arg.Any<CancellationToken>())
            .Returns(true);

        var exception = await Assert.ThrowsAsync<ConflictException>(() => _handler.Handle(CreateClientCommands.Nit(), CancellationToken.None));

        Assert.Equal(ErrorCode.ClientDocumentAlreadyRegistered, exception.Code);
        _clientRepository.DidNotReceiveWithAnyArgs().Add(default!);
        await _unitOfWork.DidNotReceiveWithAnyArgs().SaveChangesAsync(default);
    }
}
