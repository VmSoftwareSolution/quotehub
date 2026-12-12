using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using QuoteHub.Api.Policies;
using QuoteHub.Application.Abstractions.Messaging;
using QuoteHub.Application.Common.Responses;
using QuoteHub.Application.Features.Tenants.CreateTenant.Commands;
using QuoteHub.Application.Features.Tenants.CreateTenant.Dtos;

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
}
