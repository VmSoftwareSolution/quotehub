using QuoteHub.Application.Abstractions.Messaging;
using QuoteHub.Application.Common.Responses;
using QuoteHub.Application.Features.Clients.CreateClient.Dtos;
using QuoteHub.Application.Features.Clients.CreateClient.Mappers;
using QuoteHub.Application.Interfaces;
using QuoteHub.Domain.Entities;
using QuoteHub.Domain.Exceptions;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Features.Clients.CreateClient.Commands;

public sealed class CreateClientCommandHandler(IClientRepository clientRepository, IUnitOfWork unitOfWork, TimeProvider timeProvider)
    : IRequestHandler<CreateClientCommand, ResultDto<CreateClientResponseDto>>
{
    private readonly IClientRepository _clientRepository = clientRepository;
    private readonly IUnitOfWork _unitOfWork = unitOfWork;
    private readonly TimeProvider _timeProvider = timeProvider;

    public async Task<ResultDto<CreateClientResponseDto>> Handle(CreateClientCommand request, CancellationToken cancellationToken)
    {
        var client = request.Client.ToClientEntity(request.TenantId, _timeProvider.GetUtcNow());

        await EnsureDocumentIsAvailableAsync(client, cancellationToken);

        await SaveInDatabaseAsync(client, cancellationToken);

        return CreateClientMapper.ToResult(client);
    }

    private async Task EnsureDocumentIsAvailableAsync(ClientEntity client, CancellationToken cancellationToken)
    {
        if (await _clientRepository.IsDocumentTakenAsync(client, cancellationToken))
        {
            throw new ConflictException(ErrorCode.ClientDocumentAlreadyRegistered, Message.ClientDocumentAlreadyRegistered);
        }
    }

    private async Task SaveInDatabaseAsync(ClientEntity client, CancellationToken cancellationToken)
    {
        _clientRepository.Add(client);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
