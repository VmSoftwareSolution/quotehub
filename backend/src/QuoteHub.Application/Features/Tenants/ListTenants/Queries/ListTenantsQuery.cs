using QuoteHub.Application.Abstractions.Messaging;
using QuoteHub.Application.Common.Pagination;
using QuoteHub.Application.Common.Responses;
using QuoteHub.Application.Features.Tenants.ListTenants.Dtos;

namespace QuoteHub.Application.Features.Tenants.ListTenants.Queries;

public sealed record ListTenantsQuery(ListTenantsRequestDto Filter) : IRequest<ResultDto<PagedResultDto<TenantSummaryDto>>>;
