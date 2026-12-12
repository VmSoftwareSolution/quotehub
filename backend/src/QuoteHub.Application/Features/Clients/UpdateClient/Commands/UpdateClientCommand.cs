using QuoteHub.Application.Abstractions.Messaging;
using QuoteHub.Application.Common.Responses;
using QuoteHub.Application.Features.Clients.UpdateClient.Dtos;

namespace QuoteHub.Application.Features.Clients.UpdateClient.Commands;

public sealed record UpdateClientCommand(Guid TenantId, Guid ClientId, UpdateClientRequestDto Client)
    : IRequest<ResultDto<UpdateClientResponseDto>>;
