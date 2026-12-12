using QuoteHub.Application.Abstractions.Messaging;
using QuoteHub.Application.Common.Responses;
using QuoteHub.Application.Features.Tenants.GetTenant.Dtos;

namespace QuoteHub.Application.Features.Tenants.GetTenant.Queries;

public sealed record GetTenantQuery(Guid TenantId) : IRequest<ResultDto<TenantDetailDto>>;
