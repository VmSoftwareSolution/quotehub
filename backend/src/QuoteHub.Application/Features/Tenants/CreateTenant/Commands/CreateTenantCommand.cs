using QuoteHub.Application.Abstractions.Messaging;
using QuoteHub.Application.Common.Responses;
using QuoteHub.Application.Features.Tenants.CreateTenant.Dtos;

namespace QuoteHub.Application.Features.Tenants.CreateTenant.Commands;

public sealed record CreateTenantCommand(CreateTenantRequestDto Tenant) : IRequest<ResultDto<CreateTenantResponseDto>>;
