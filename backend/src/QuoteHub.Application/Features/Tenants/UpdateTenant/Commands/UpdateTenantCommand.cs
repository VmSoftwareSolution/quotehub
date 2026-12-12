using QuoteHub.Application.Abstractions.Messaging;
using QuoteHub.Application.Common.Responses;
using QuoteHub.Application.Features.Tenants.UpdateTenant.Dtos;

namespace QuoteHub.Application.Features.Tenants.UpdateTenant.Commands;

public sealed record UpdateTenantCommand(Guid TenantId, UpdateTenantRequestDto Tenant) : IRequest<ResultDto<UpdateTenantResponseDto>>;
