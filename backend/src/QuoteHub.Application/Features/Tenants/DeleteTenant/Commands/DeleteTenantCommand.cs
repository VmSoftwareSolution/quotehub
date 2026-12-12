using QuoteHub.Application.Abstractions.Messaging;
using QuoteHub.Application.Common.Responses;
using QuoteHub.Application.Features.Tenants.DeleteTenant.Dtos;

namespace QuoteHub.Application.Features.Tenants.DeleteTenant.Commands;

public sealed record DeleteTenantCommand(Guid TenantId) : IRequest<ResultDto<DeleteTenantResponseDto>>;
