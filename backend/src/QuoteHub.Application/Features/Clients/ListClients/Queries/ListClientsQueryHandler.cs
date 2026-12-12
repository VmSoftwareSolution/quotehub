using QuoteHub.Application.Abstractions.Messaging;
using QuoteHub.Application.Common.Pagination;
using QuoteHub.Application.Common.Responses;
using QuoteHub.Application.Features.Clients.ListClients.Dtos;
using QuoteHub.Application.Features.Clients.ListClients.Mappers;
using QuoteHub.Application.Interfaces;

namespace QuoteHub.Application.Features.Clients.ListClients.Queries;

public sealed class ListClientsQueryHandler(IClientRepository clientRepository)
    : IRequestHandler<ListClientsQuery, ResultDto<PagedResultDto<ClientSummaryDto>>>
{
    private readonly IClientRepository _clientRepository = clientRepository;

    public async Task<ResultDto<PagedResultDto<ClientSummaryDto>>> Handle(ListClientsQuery request, CancellationToken cancellationToken)
    {
        var criteria = request.Filter.ToCriteria(request.TenantId);

        var clients = await _clientRepository.ListAsync(criteria, cancellationToken);

        return clients.ToResult(criteria);
    }
}
