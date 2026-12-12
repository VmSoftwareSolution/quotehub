using NSubstitute;
using QuoteHub.Application.Features.Clients.GetClient.Queries;
using QuoteHub.Application.Interfaces;
using QuoteHub.Domain.Enums;
using QuoteHub.Domain.Exceptions;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Tests.Features.Clients.GetClient;

public class GetClientQueryHandlerTests
{
    private readonly IClientRepository _clientRepository = Substitute.For<IClientRepository>();
    private readonly GetClientQueryHandler _handler;

    public GetClientQueryHandlerTests()
    {
        _handler = new GetClientQueryHandler(_clientRepository);
    }

    [Fact]
    public async Task Handle_ClientOfTheTenant_ReturnsItsDetail()
    {
        var client = ClientEntities.Acme();
        _clientRepository.FindByIdAsync(client.TenantId, client.Id, Arg.Any<CancellationToken>()).Returns(client);

        var result = await _handler.Handle(new GetClientQuery(client.TenantId, client.Id), CancellationToken.None);

        Assert.Equal(Message.ClientRetrieved, result.Message);
        var detail = result.Results;
        Assert.Equal(client.Id, detail.Id);
        Assert.Equal(client.TenantId, detail.TenantId);
        Assert.Equal("Acme S.A.S.", detail.Name);
        Assert.Equal(DocumentType.NIT, detail.DocumentType);
        Assert.Equal(ClientEntities.Nit, detail.DocumentNumber);
        Assert.Equal(ClientEntities.NitVerificationDigit, detail.VerificationDigit);
        Assert.Equal(client.Address, detail.Address);
        Assert.Equal(client.City, detail.City);
        Assert.Equal(client.ContactName, detail.ContactName);
        Assert.Equal(client.ContactEmail, detail.ContactEmail);
        Assert.Equal(client.ContactPhone, detail.ContactPhone);
        Assert.True(detail.IsActive);
        Assert.Equal(ClientEntities.CreatedAt, detail.CreatedAt);
    }

    [Fact]
    public async Task Handle_ClientOfAnotherTenant_ThrowsNotFound()
    {
        var exception = await Assert.ThrowsAsync<NotFoundException>(() =>
            _handler.Handle(new GetClientQuery(Guid.CreateVersion7(), Guid.CreateVersion7()), CancellationToken.None));

        Assert.Equal(ErrorCode.ClientNotFound, exception.Code);
    }
}
