using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using QuoteHub.Api.Policies;
using QuoteHub.Application.Abstractions.Messaging;
using QuoteHub.Application.Common.Pagination;
using QuoteHub.Application.Common.Responses;
using QuoteHub.Application.Features.Tenants.CreateTenant.Commands;
using QuoteHub.Application.Features.Tenants.CreateTenant.Dtos;
using QuoteHub.Application.Features.Tenants.DeleteTenant.Commands;
using QuoteHub.Application.Features.Tenants.DeleteTenant.Dtos;
using QuoteHub.Application.Features.Tenants.GetTenant.Dtos;
using QuoteHub.Application.Features.Tenants.GetTenant.Queries;
using QuoteHub.Application.Features.Tenants.ListTenants.Dtos;
using QuoteHub.Application.Features.Tenants.ListTenants.Queries;
using QuoteHub.Application.Features.Tenants.UpdateTenant.Commands;
using QuoteHub.Application.Features.Tenants.UpdateTenant.Dtos;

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

    [HttpGet("{tenantId:guid}")]
    [EndpointSummary("Consultar un tenant")]
    [EndpointDescription("Detalle de un espacio de trabajo, incluidos sus RUT. Exclusivo del rol super_admin.")]
    [ProducesResponseType<ResultDto<TenantDetailDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<Ok<ResultDto<TenantDetailDto>>> Get(Guid tenantId, CancellationToken cancellationToken)
        => TypedResults.Ok(await Sender.Send(new GetTenantQuery(tenantId), cancellationToken));

    [HttpPut("{tenantId:guid}")]
    [EndpointSummary("Actualizar un tenant")]
    [EndpointDescription(
        "Actualiza nombre visible, razón social, RUT, exigencia de aprobación del PDF y estado de un espacio de trabajo. " +
        "El tipo de persona y la identificación no se pueden cambiar. Al desactivarlo se deshabilitan sus usuarios en " +
        "Keycloak y al activarlo se habilitan de nuevo. Exclusivo del rol super_admin.")]
    [ProducesResponseType<ResultDto<UpdateTenantResponseDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<HttpValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<Ok<ResultDto<UpdateTenantResponseDto>>> Update(Guid tenantId, UpdateTenantRequestDto request, CancellationToken cancellationToken)
        => TypedResults.Ok(await Sender.Send(new UpdateTenantCommand(tenantId, request), cancellationToken));

    [HttpDelete("{tenantId:guid}")]
    [EndpointSummary("Eliminar un tenant (borrado lógico)")]
    [EndpointDescription(
        "Marca el espacio de trabajo como inactivo y deshabilita a sus usuarios en Keycloak, cerrando sus sesiones. " +
        "No borra datos: el tenant sigue en el listado como inactivo y se puede reactivar con la actualización. " +
        "Exclusivo del rol super_admin.")]
    [ProducesResponseType<ResultDto<DeleteTenantResponseDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<Ok<ResultDto<DeleteTenantResponseDto>>> Delete(Guid tenantId, CancellationToken cancellationToken)
        => TypedResults.Ok(await Sender.Send(new DeleteTenantCommand(tenantId), cancellationToken));
}
