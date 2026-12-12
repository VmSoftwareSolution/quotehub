using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using QuoteHub.Api.Policies;
using QuoteHub.Application.Abstractions.Messaging;
using QuoteHub.Application.Common.Responses;
using QuoteHub.Application.Features.BillingProfiles.GetBillingProfile.Dtos;
using QuoteHub.Application.Features.BillingProfiles.GetBillingProfile.Queries;
using QuoteHub.Application.Features.BillingProfiles.UpdateBillingProfile.Commands;
using QuoteHub.Application.Features.BillingProfiles.UpdateBillingProfile.Dtos;

namespace QuoteHub.Api.Controllers;

[Route("api/tenants/{tenantId:guid}/billing-profile")]
[Tags("BillingProfile")]
[Authorize(Policy = AuthorizationPolicies.TenantMember)]
public sealed class BillingProfileController(ISender sender) : ApiControllerBase(sender)
{
    [HttpGet]
    [EndpointSummary("Consultar el perfil de cobro")]
    [EndpointDescription(
        "Datos generales con los que el espacio de trabajo emite sus cuentas de cobro: el emisor (nombre y documento del " +
        "tenant, de solo lectura) y el perfil (RUT, contacto, cuenta bancaria y declaraciones). `profile` es null si aún no " +
        "se ha configurado. Disponible para cualquier usuario activo del espacio de trabajo.")]
    [ProducesResponseType<ResultDto<BillingProfileDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<Ok<ResultDto<BillingProfileDto>>> Get(Guid tenantId, CancellationToken cancellationToken)
        => TypedResults.Ok(await Sender.Send(new GetBillingProfileQuery(tenantId), cancellationToken));

    [HttpPut]
    [Authorize(Policy = AuthorizationPolicies.TenantAdmin)]
    [EndpointSummary("Guardar el perfil de cobro")]
    [EndpointDescription(
        "Crea o actualiza los datos generales del beneficiario que aparecen en todas las cuentas de cobro. Las cuentas ya " +
        "descargadas conservan el documento con el que se congelaron. Exclusivo de un administrador activo del espacio de trabajo.")]
    [ProducesResponseType<ResultDto<UpdateBillingProfileResponseDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<HttpValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<Ok<ResultDto<UpdateBillingProfileResponseDto>>> Update(
        Guid tenantId, UpdateBillingProfileRequestDto request, CancellationToken cancellationToken)
        => TypedResults.Ok(await Sender.Send(new UpdateBillingProfileCommand(tenantId, request), cancellationToken));
}
