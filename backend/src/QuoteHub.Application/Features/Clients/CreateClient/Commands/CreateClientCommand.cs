using QuoteHub.Application.Abstractions.Messaging;
using QuoteHub.Application.Common.Responses;
using QuoteHub.Application.Features.Clients.CreateClient.Dtos;

namespace QuoteHub.Application.Features.Clients.CreateClient.Commands;

public sealed record CreateClientCommand(Guid TenantId, CreateClientRequestDto Client) : IRequest<ResultDto<CreateClientResponseDto>>;
