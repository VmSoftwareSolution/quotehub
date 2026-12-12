using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using QuoteHub.Api.Policies;
using QuoteHub.Application.Abstractions.Messaging;
using QuoteHub.Application.Common.Pagination;
using QuoteHub.Application.Common.Responses;
using QuoteHub.Application.Features.QuoteReasons.CreateQuoteReason.Commands;
using QuoteHub.Application.Features.QuoteReasons.CreateQuoteReason.Dtos;
using QuoteHub.Application.Features.QuoteReasons.DeleteQuoteReason.Commands;
using QuoteHub.Application.Features.QuoteReasons.DeleteQuoteReason.Dtos;
using QuoteHub.Application.Features.QuoteReasons.GetQuoteReason.Dtos;
using QuoteHub.Application.Features.QuoteReasons.GetQuoteReason.Queries;
using QuoteHub.Application.Features.QuoteReasons.ListQuoteReasons.Dtos;
using QuoteHub.Application.Features.QuoteReasons.ListQuoteReasons.Queries;
using QuoteHub.Application.Features.QuoteReasons.UpdateQuoteReason.Commands;
using QuoteHub.Application.Features.QuoteReasons.UpdateQuoteReason.Dtos;

namespace QuoteHub.Api.Controllers;

[Route("api/tenants/{tenantId:guid}/quote-reasons")]
[Tags("QuoteReasons")]
[Authorize(Policy = AuthorizationPolicies.TenantMember)]
public sealed class QuoteReasonsController(ISender sender) : ApiControllerBase(sender)
{
    [HttpPost]
    [EndpointSummary("Crear un motivo de cotización")]
    [EndpointDescription(
        "Crea un motivo de cotización (ej. repuestos, soporte) con su nombre, una abreviación de exactamente 2 letras " +
        "que se usará en las cotizaciones (se guarda en mayúscula) y una descripción. Nombre y abreviación son únicos en " +
        "el espacio de trabajo, incluidos los motivos inactivos. Disponible para cualquier usuario activo del espacio de trabajo.")]
    [ProducesResponseType<ResultDto<CreateQuoteReasonResponseDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType<HttpValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<Created<ResultDto<CreateQuoteReasonResponseDto>>> Create(
        Guid tenantId, CreateQuoteReasonRequestDto request, CancellationToken cancellationToken)
        => TypedResults.Created((string?)null, await Sender.Send(new CreateQuoteReasonCommand(tenantId, request), cancellationToken));

    [HttpGet]
    [EndpointSummary("Listar motivos de cotización")]
    [EndpointDescription(
        "Lista paginada de los motivos de cotización del espacio de trabajo. Filtros opcionales: `search` (nombre, " +
        "abreviación o descripción, contiene, sin distinguir mayúsculas) e `is_active`. Orden con `sort_by` (`name`, " +
        "`abbreviation`, `status`, `created_at`; por defecto `name`) y `sort_order` (`asc`, `desc`; por defecto `desc` " +
        "para `created_at` y `asc` para los demás). Disponible para cualquier usuario activo del espacio de trabajo.")]
    [ProducesResponseType<ResultDto<PagedResultDto<QuoteReasonSummaryDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType<HttpValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<Ok<ResultDto<PagedResultDto<QuoteReasonSummaryDto>>>> List(
        Guid tenantId, [FromQuery] ListQuoteReasonsRequestDto request, CancellationToken cancellationToken)
        => TypedResults.Ok(await Sender.Send(new ListQuoteReasonsQuery(tenantId, request), cancellationToken));

    [HttpGet("{quoteReasonId:guid}")]
    [EndpointSummary("Consultar un motivo de cotización")]
    [EndpointDescription("Detalle de un motivo de cotización del espacio de trabajo. Disponible para cualquier usuario activo del espacio de trabajo.")]
    [ProducesResponseType<ResultDto<QuoteReasonDetailDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<Ok<ResultDto<QuoteReasonDetailDto>>> Get(Guid tenantId, Guid quoteReasonId, CancellationToken cancellationToken)
        => TypedResults.Ok(await Sender.Send(new GetQuoteReasonQuery(tenantId, quoteReasonId), cancellationToken));

    [HttpPut("{quoteReasonId:guid}")]
    [EndpointSummary("Actualizar un motivo de cotización")]
    [EndpointDescription(
        "Actualiza nombre, abreviación, descripción y estado del motivo. Con `is_active = true` se reactiva un motivo " +
        "eliminado. Disponible para cualquier usuario activo del espacio de trabajo.")]
    [ProducesResponseType<ResultDto<UpdateQuoteReasonResponseDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<HttpValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<Ok<ResultDto<UpdateQuoteReasonResponseDto>>> Update(
        Guid tenantId, Guid quoteReasonId, UpdateQuoteReasonRequestDto request, CancellationToken cancellationToken)
        => TypedResults.Ok(await Sender.Send(new UpdateQuoteReasonCommand(tenantId, quoteReasonId, request), cancellationToken));

    [HttpDelete("{quoteReasonId:guid}")]
    [EndpointSummary("Eliminar un motivo de cotización (borrado lógico)")]
    [EndpointDescription(
        "Marca el motivo como inactivo: deja de estar disponible para nuevas cotizaciones, pero conserva sus datos y su " +
        "abreviación, y se puede reactivar con la actualización. Disponible para cualquier usuario activo del espacio de trabajo.")]
    [ProducesResponseType<ResultDto<DeleteQuoteReasonResponseDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<Ok<ResultDto<DeleteQuoteReasonResponseDto>>> Delete(Guid tenantId, Guid quoteReasonId, CancellationToken cancellationToken)
        => TypedResults.Ok(await Sender.Send(new DeleteQuoteReasonCommand(tenantId, quoteReasonId), cancellationToken));
}
