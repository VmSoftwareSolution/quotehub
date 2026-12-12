using QuoteHub.Application.Abstractions.Messaging;
using QuoteHub.Application.Common.Responses;
using QuoteHub.Application.Features.Clients.DeleteClient.Dtos;

namespace QuoteHub.Application.Features.Clients.DeleteClient.Commands;

public sealed record DeleteClientCommand(Guid TenantId, Guid ClientId) : IRequest<ResultDto<DeleteClientResponseDto>>;
