using QuoteHub.Application.Abstractions.Messaging;
using QuoteHub.Application.Common.Responses;
using QuoteHub.Application.Features.Clients.GetClient.Dtos;
using QuoteHub.Application.Features.Clients.GetClient.Mappers;
using QuoteHub.Application.Interfaces;
using QuoteHub.Domain.Entities;
using QuoteHub.Domain.Exceptions;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Features.Clients.GetClient.Queries;

public sealed class GetClientQueryHandler(IClientRepository clientRepository) : IRequestHandler<GetClientQuery, ResultDto<ClientDetailDto>>
{
    private readonly IClientRepository _clientRepository = clientRepository;

    public async Task<ResultDto<ClientDetailDto>> Handle(GetClientQuery request, CancellationToken cancellationToken)
    {
        var client = await GetClientAsync(request.TenantId, request.ClientId, cancellationToken);

        return client.ToResult();
    }

    private async Task<ClientEntity> GetClientAsync(Guid tenantId, Guid clientId, CancellationToken cancellationToken) =>
        await _clientRepository.FindByIdAsync(tenantId, clientId, cancellationToken)
            ?? throw new NotFoundException(ErrorCode.ClientNotFound, Message.ClientNotFound);
}
