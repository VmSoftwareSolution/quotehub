using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using QuoteHub.Api.Extensions;
using QuoteHub.Api.Policies;
using QuoteHub.Application.Abstractions.Messaging;
using QuoteHub.Application.Common.Pagination;
using QuoteHub.Application.Common.Responses;
using QuoteHub.Application.Features.Users.CreateUser.Commands;
using QuoteHub.Application.Features.Users.CreateUser.Dtos;
using QuoteHub.Application.Features.Users.DeleteUser.Commands;
using QuoteHub.Application.Features.Users.DeleteUser.Dtos;
using QuoteHub.Application.Features.Users.GetUser.Dtos;
using QuoteHub.Application.Features.Users.GetUser.Queries;
using QuoteHub.Application.Features.Users.ListUsers.Dtos;
using QuoteHub.Application.Features.Users.ListUsers.Queries;
using QuoteHub.Application.Features.Users.UpdateUser.Commands;
using QuoteHub.Application.Features.Users.UpdateUser.Dtos;

namespace QuoteHub.Api.Controllers;

[Route("api/tenants/{tenantId:guid}/users")]
[Tags("Users")]
[Authorize(Policy = AuthorizationPolicies.TenantAdmin)]
public sealed class UsersController(ISender sender) : ApiControllerBase(sender)
{
    [HttpPost]
    [EndpointSummary("Crear un usuario del tenant")]
    [EndpointDescription(
        "Crea un usuario con su rol (admin, supervisor o vendedor) dentro del espacio de trabajo. Si el correo ya tiene " +
        "cuenta en QuoteHub, la vincula sin cambiar su contraseña; si no, la crea con contraseña temporal que debe cambiar " +
        "en el primer ingreso. Exclusivo de un administrador activo del espacio de trabajo.")]
    [ProducesResponseType<ResultDto<CreateUserResponseDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType<HttpValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<Created<ResultDto<CreateUserResponseDto>>> Create(Guid tenantId, CreateUserRequestDto request, CancellationToken cancellationToken)
        => TypedResults.Created((string?)null, await Sender.Send(new CreateUserCommand(tenantId, request), cancellationToken));

    [HttpGet]
    [EndpointSummary("Listar usuarios del tenant")]
    [EndpointDescription(
        "Lista paginada de los usuarios del espacio de trabajo. Filtros opcionales: `search` (nombre o correo, contiene, " +
        "sin distinguir mayúsculas), `role` (`admin`, `supervisor`, `vendedor`) e `is_active`. Orden con `sort_by` " +
        "(`name`, `email`, `role`, `status`, `created_at`; por defecto `created_at`) y `sort_order` (`asc`, `desc`; por " +
        "defecto `desc` para `created_at` y `asc` para los demás). Exclusivo de un administrador activo del espacio de trabajo.")]
    [ProducesResponseType<ResultDto<PagedResultDto<UserSummaryDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType<HttpValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<Ok<ResultDto<PagedResultDto<UserSummaryDto>>>> List(Guid tenantId, [FromQuery] ListUsersRequestDto request, CancellationToken cancellationToken)
        => TypedResults.Ok(await Sender.Send(new ListUsersQuery(tenantId, request), cancellationToken));

    [HttpGet("{userId:guid}")]
    [EndpointSummary("Consultar un usuario del tenant")]
    [EndpointDescription("Detalle de un usuario del espacio de trabajo. Exclusivo de un administrador activo del espacio de trabajo.")]
    [ProducesResponseType<ResultDto<UserDetailDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<Ok<ResultDto<UserDetailDto>>> Get(Guid tenantId, Guid userId, CancellationToken cancellationToken)
        => TypedResults.Ok(await Sender.Send(new GetUserQuery(tenantId, userId), cancellationToken));

    [HttpPut("{userId:guid}")]
    [EndpointSummary("Actualizar un usuario del tenant")]
    [EndpointDescription(
        "Actualiza cédula, nombre, rol y estado del usuario en este espacio de trabajo. El correo no se puede cambiar. " +
        "Al desactivarlo se deshabilita su cuenta en Keycloak si no tiene otro espacio de trabajo activo, y al activarlo " +
        "se habilita de nuevo. Un administrador no puede cambiar su propio rol ni desactivarse. Exclusivo de un " +
        "administrador activo del espacio de trabajo.")]
    [ProducesResponseType<ResultDto<UpdateUserResponseDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<HttpValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<Ok<ResultDto<UpdateUserResponseDto>>> Update(Guid tenantId, Guid userId, UpdateUserRequestDto request, CancellationToken cancellationToken)
        => TypedResults.Ok(await Sender.Send(new UpdateUserCommand(tenantId, userId, User.GetIdentityId(), request), cancellationToken));

    [HttpDelete("{userId:guid}")]
    [EndpointSummary("Eliminar un usuario del tenant (borrado lógico)")]
    [EndpointDescription(
        "Marca el usuario como inactivo en este espacio de trabajo y, si no tiene otro espacio de trabajo activo, " +
        "deshabilita su cuenta en Keycloak y cierra sus sesiones. No borra datos: se puede reactivar con la actualización. " +
        "Un administrador no puede eliminarse a sí mismo. Exclusivo de un administrador activo del espacio de trabajo.")]
    [ProducesResponseType<ResultDto<DeleteUserResponseDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<Ok<ResultDto<DeleteUserResponseDto>>> Delete(Guid tenantId, Guid userId, CancellationToken cancellationToken)
        => TypedResults.Ok(await Sender.Send(new DeleteUserCommand(tenantId, userId, User.GetIdentityId()), cancellationToken));
}
