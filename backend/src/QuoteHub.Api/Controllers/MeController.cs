using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using QuoteHub.Api.Extensions;
using QuoteHub.Application.Abstractions.Messaging;
using QuoteHub.Application.Common.Responses;
using QuoteHub.Application.Features.Users.RegisterSignIn.Commands;
using QuoteHub.Application.Features.Users.RegisterSignIn.Dtos;
using QuoteHub.Application.Features.Workspaces.ListMyWorkspaces.Dtos;
using QuoteHub.Application.Features.Workspaces.ListMyWorkspaces.Queries;

namespace QuoteHub.Api.Controllers;

[Route("api/me")]
[Tags("Me")]
[Authorize]
public sealed class MeController(ISender sender) : ApiControllerBase(sender)
{
    [HttpGet("workspaces")]
    [EndpointSummary("Listar mis espacios de trabajo")]
    [EndpointDescription(
        "Espacios de trabajo habilitados a los que pertenece el usuario autenticado, con su rol en cada uno, " +
        "ordenados por nombre. Solo incluye tenants activos donde su membresía está activa.")]
    [ProducesResponseType<ResultDto<IReadOnlyList<WorkspaceDto>>>(StatusCodes.Status200OK)]
    public async Task<Ok<ResultDto<IReadOnlyList<WorkspaceDto>>>> ListWorkspaces(CancellationToken cancellationToken)
        => TypedResults.Ok(await Sender.Send(new ListMyWorkspacesQuery(User.GetIdentityId()), cancellationToken));

    [HttpPost("sign-ins")]
    [EndpointSummary("Registrar un ingreso")]
    [EndpointDescription(
        "Lo llama el frontend al completar el inicio de sesión. Keycloak solo emite el token después de que el usuario " +
        "cambia la contraseña temporal, así que este registro marca como cumplido el cambio de contraseña en todas sus " +
        "membresías. Es idempotente.")]
    [ProducesResponseType<ResultDto<RegisterSignInResponseDto>>(StatusCodes.Status200OK)]
    public async Task<Ok<ResultDto<RegisterSignInResponseDto>>> RegisterSignIn(CancellationToken cancellationToken)
        => TypedResults.Ok(await Sender.Send(new RegisterSignInCommand(User.GetIdentityId()), cancellationToken));
}
