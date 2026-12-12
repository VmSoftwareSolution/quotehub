using QuoteHub.Application.Abstractions.Messaging;
using QuoteHub.Application.Common.Responses;
using QuoteHub.Application.Features.Clients.UpdateClient.Dtos;
using QuoteHub.Application.Features.Clients.UpdateClient.Mappers;
using QuoteHub.Application.Interfaces;
using QuoteHub.Domain.Entities;
using QuoteHub.Domain.Exceptions;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Features.Clients.UpdateClient.Commands;

public sealed class UpdateClientCommandHandler(IClientRepository clientRepository, IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateClientCommand, ResultDto<UpdateClientResponseDto>>
{
    private readonly IClientRepository _clientRepository = clientRepository;
    private readonly IUnitOfWork _unitOfWork = unitOfWork;

    public async Task<ResultDto<UpdateClientResponseDto>> Handle(UpdateClientCommand request, CancellationToken cancellationToken)
    {
        var client = await GetClientAsync(request.TenantId, request.ClientId, cancellationToken);

        request.Client.ApplyTo(client);

        await EnsureDocumentIsAvailableAsync(client, cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return UpdateClientMapper.ToResult(client);
    }

    private async Task<ClientEntity> GetClientAsync(Guid tenantId, Guid clientId, CancellationToken cancellationToken) =>
        await _clientRepository.FindByIdAsync(tenantId, clientId, cancellationToken)
            ?? throw new NotFoundException(ErrorCode.ClientNotFound, Message.ClientNotFound);

    private async Task EnsureDocumentIsAvailableAsync(ClientEntity client, CancellationToken cancellationToken)
    {
        if (await _clientRepository.IsDocumentTakenAsync(client, cancellationToken))
        {
            throw new ConflictException(ErrorCode.ClientDocumentAlreadyRegistered, Message.ClientDocumentAlreadyRegistered);
        }
    }
}
