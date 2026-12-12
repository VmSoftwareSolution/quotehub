using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using QuoteHub.Api.Policies;
using QuoteHub.Application.Abstractions.Messaging;
using QuoteHub.Application.Common.Pagination;
using QuoteHub.Application.Common.Responses;
using QuoteHub.Application.Features.Tenants.CreateTenant.Commands;
using QuoteHub.Application.Features.Tenants.CreateTenant.Dtos;
using QuoteHub.Application.Features.Tenants.ListTenants.Dtos;
using QuoteHub.Application.Features.Tenants.ListTenants.Queries;

namespace QuoteHub.Api.Controllers;

[Route("api/admin/tenants")]
[Tags("Tenants")]
[Authorize(Policy = AuthorizationPolicies.SuperAdmin)]
public sealed class TenantsController(ISender sender) : ApiControllerBase(sender)
{
    [HttpPost]
    [EndpointSummary("Crear un tenant")]
    [EndpointDescription(
        "Crea un espacio de trabajo (persona natural o jurídica) y su administrador inicial en Keycloak, " +
        "con contraseña temporal que debe cambiar en el primer ingreso. Exclusivo del rol super_admin.")]
    [ProducesResponseType<ResultDto<CreateTenantResponseDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType<HttpValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<Created<ResultDto<CreateTenantResponseDto>>> Create(CreateTenantRequestDto request, CancellationToken cancellationToken)
        => TypedResults.Created((string?)null, await Sender.Send(new CreateTenantCommand(request), cancellationToken));

    [HttpGet]
    [EndpointSummary("Listar tenants")]
    [EndpointDescription(
        "Lista paginada de los espacios de trabajo. Filtros opcionales: `name` (nombre visible o razón social, " +
        "contiene, sin distinguir mayúsculas), `document_number` (identificación, contiene los dígitos escritos) e " +
        "`is_active`. Orden con `sort_by` (`name`, `document_number`, `status`, `created_at`; por defecto `created_at`) " +
        "y `sort_order` (`asc`, `desc`; por defecto `desc` para `created_at` y `asc` para los demás). " +
        "Exclusivo del rol super_admin.")]
    [ProducesResponseType<ResultDto<PagedResultDto<TenantSummaryDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType<HttpValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<Ok<ResultDto<PagedResultDto<TenantSummaryDto>>>> List([FromQuery] ListTenantsRequestDto request, CancellationToken cancellationToken)
        => TypedResults.Ok(await Sender.Send(new ListTenantsQuery(request), cancellationToken));
}
