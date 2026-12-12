using QuoteHub.Application.Abstractions.Messaging;
using QuoteHub.Application.Common.Responses;
using QuoteHub.Application.Features.Clients.DeleteClient.Dtos;
using QuoteHub.Application.Features.Clients.DeleteClient.Mappers;
using QuoteHub.Application.Interfaces;
using QuoteHub.Domain.Entities;
using QuoteHub.Domain.Exceptions;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Features.Clients.DeleteClient.Commands;

public sealed class DeleteClientCommandHandler(IClientRepository clientRepository, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteClientCommand, ResultDto<DeleteClientResponseDto>>
{
    private readonly IClientRepository _clientRepository = clientRepository;
    private readonly IUnitOfWork _unitOfWork = unitOfWork;

    public async Task<ResultDto<DeleteClientResponseDto>> Handle(DeleteClientCommand request, CancellationToken cancellationToken)
    {
        var client = await GetClientAsync(request.TenantId, request.ClientId, cancellationToken);
        EnsureIsActive(client);

        client.MarkInactive();

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return DeleteClientMapper.ToResult(client);
    }

    private async Task<ClientEntity> GetClientAsync(Guid tenantId, Guid clientId, CancellationToken cancellationToken) =>
        await _clientRepository.FindByIdAsync(tenantId, clientId, cancellationToken)
            ?? throw new NotFoundException(ErrorCode.ClientNotFound, Message.ClientNotFound);

    private static void EnsureIsActive(ClientEntity client)
    {
        if (!client.IsActive)
        {
            throw new ConflictException(ErrorCode.ClientAlreadyInactive, Message.ClientAlreadyInactive);
        }
    }
}
