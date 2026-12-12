using QuoteHub.Application.Abstractions.Messaging;
using QuoteHub.Application.Common.Pagination;
using QuoteHub.Application.Common.Responses;
using QuoteHub.Application.Features.Clients.ListClients.Dtos;

namespace QuoteHub.Application.Features.Clients.ListClients.Queries;

public sealed record ListClientsQuery(Guid TenantId, ListClientsRequestDto Filter) : IRequest<ResultDto<PagedResultDto<ClientSummaryDto>>>;
