using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using QuoteHub.Api.Policies;
using QuoteHub.Application.Abstractions.Messaging;
using QuoteHub.Application.Common.Pagination;
using QuoteHub.Application.Common.Responses;
using QuoteHub.Application.Features.Clients.CreateClient.Commands;
using QuoteHub.Application.Features.Clients.CreateClient.Dtos;
using QuoteHub.Application.Features.Clients.DeleteClient.Commands;
using QuoteHub.Application.Features.Clients.DeleteClient.Dtos;
using QuoteHub.Application.Features.Clients.GetClient.Dtos;
using QuoteHub.Application.Features.Clients.GetClient.Queries;
using QuoteHub.Application.Features.Clients.ListClients.Dtos;
using QuoteHub.Application.Features.Clients.ListClients.Queries;
using QuoteHub.Application.Features.Clients.UpdateClient.Commands;
using QuoteHub.Application.Features.Clients.UpdateClient.Dtos;

namespace QuoteHub.Api.Controllers;

[Route("api/tenants/{tenantId:guid}/clients")]
[Tags("Clients")]
[Authorize(Policy = AuthorizationPolicies.TenantMember)]
public sealed class ClientsController(ISender sender) : ApiControllerBase(sender)
{
    [HttpPost]
    [EndpointSummary("Crear un cliente")]
    [EndpointDescription(
        "Registra un contratante (pagador) de cuentas de cobro con su identificación (CC o NIT con dígito de verificación), " +
        "dirección y contacto de tesorería. La identificación es única en el espacio de trabajo, incluidos los clientes " +
        "inactivos, y se guarda cifrada. Disponible para cualquier usuario activo del espacio de trabajo.")]
    [ProducesResponseType<ResultDto<CreateClientResponseDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType<HttpValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<Created<ResultDto<CreateClientResponseDto>>> Create(
        Guid tenantId, CreateClientRequestDto request, CancellationToken cancellationToken)
        => TypedResults.Created((string?)null, await Sender.Send(new CreateClientCommand(tenantId, request), cancellationToken));

    [HttpGet]
    [EndpointSummary("Listar clientes")]
    [EndpointDescription(
        "Lista paginada de los clientes del espacio de trabajo. Filtros opcionales: `search` (nombre, ciudad o contacto, " +
        "contiene; o número de identificación exacto) e `is_active`. Orden con `sort_by` (`name`, `city`, `status`, " +
        "`created_at`; por defecto `name`) y `sort_order` (`asc`, `desc`). Disponible para cualquier usuario activo del espacio de trabajo.")]
    [ProducesResponseType<ResultDto<PagedResultDto<ClientSummaryDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType<HttpValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<Ok<ResultDto<PagedResultDto<ClientSummaryDto>>>> List(
        Guid tenantId, [FromQuery] ListClientsRequestDto request, CancellationToken cancellationToken)
        => TypedResults.Ok(await Sender.Send(new ListClientsQuery(tenantId, request), cancellationToken));

    [HttpGet("{clientId:guid}")]
    [EndpointSummary("Consultar un cliente")]
    [EndpointDescription("Detalle de un cliente del espacio de trabajo. Disponible para cualquier usuario activo del espacio de trabajo.")]
    [ProducesResponseType<ResultDto<ClientDetailDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<Ok<ResultDto<ClientDetailDto>>> Get(Guid tenantId, Guid clientId, CancellationToken cancellationToken)
        => TypedResults.Ok(await Sender.Send(new GetClientQuery(tenantId, clientId), cancellationToken));

    [HttpPut("{clientId:guid}")]
    [EndpointSummary("Actualizar un cliente")]
    [EndpointDescription(
        "Actualiza los datos del cliente y su estado. Con `is_active = true` se reactiva un cliente eliminado. Las cuentas " +
        "de cobro ya descargadas conservan los datos con los que se congelaron. Disponible para cualquier usuario activo del espacio de trabajo.")]
    [ProducesResponseType<ResultDto<UpdateClientResponseDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<HttpValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<Ok<ResultDto<UpdateClientResponseDto>>> Update(
        Guid tenantId, Guid clientId, UpdateClientRequestDto request, CancellationToken cancellationToken)
        => TypedResults.Ok(await Sender.Send(new UpdateClientCommand(tenantId, clientId, request), cancellationToken));

    [HttpDelete("{clientId:guid}")]
    [EndpointSummary("Eliminar un cliente (borrado lógico)")]
    [EndpointDescription(
        "Marca el cliente como inactivo: deja de estar disponible para nuevas cuentas de cobro, pero conserva sus datos y " +
        "sus cuentas existentes, y se puede reactivar con la actualización. Disponible para cualquier usuario activo del espacio de trabajo.")]
    [ProducesResponseType<ResultDto<DeleteClientResponseDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<Ok<ResultDto<DeleteClientResponseDto>>> Delete(Guid tenantId, Guid clientId, CancellationToken cancellationToken)
        => TypedResults.Ok(await Sender.Send(new DeleteClientCommand(tenantId, clientId), cancellationToken));
}
