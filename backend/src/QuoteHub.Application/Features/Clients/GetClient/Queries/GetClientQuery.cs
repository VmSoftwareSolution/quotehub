using QuoteHub.Application.Abstractions.Messaging;
using QuoteHub.Application.Common.Responses;
using QuoteHub.Application.Features.Clients.GetClient.Dtos;

namespace QuoteHub.Application.Features.Clients.GetClient.Queries;

public sealed record GetClientQuery(Guid TenantId, Guid ClientId) : IRequest<ResultDto<ClientDetailDto>>;
