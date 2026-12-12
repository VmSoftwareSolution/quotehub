using NSubstitute;
using QuoteHub.Application.Features.Clients.ListClients.Dtos;
using QuoteHub.Application.Features.Clients.ListClients.Queries;
using QuoteHub.Application.Interfaces;
using QuoteHub.Domain.Entities;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Tests.Features.Clients.ListClients;

public class ListClientsQueryHandlerTests
{
    private readonly IClientRepository _clientRepository = Substitute.For<IClientRepository>();

    [Fact]
    public async Task Handle_ListsOnlyTheRequestedTenantWithItsFilters()
    {
        var client = ClientEntities.Acme();
        _clientRepository.ListAsync(Arg.Any<ClientListCriteria>(), Arg.Any<CancellationToken>())
            .Returns(new PagedEntities<ClientEntity>([client], 1));
        var handler = new ListClientsQueryHandler(_clientRepository);

        var result = await handler.Handle(
            new ListClientsQuery(ClientEntities.TenantId, new ListClientsRequestDto { IsActive = true, Search = " acme " }), CancellationToken.None);

        Assert.Equal(Message.ClientsListed, result.Message);
        Assert.Equal(client.Id, Assert.Single(result.Results.Items).Id);
        await _clientRepository.Received(1).ListAsync(
            Arg.Is<ClientListCriteria>(c => c.TenantId == ClientEntities.TenantId && c.IsActive == true && c.Search == "acme"),
            Arg.Any<CancellationToken>());
    }
}
