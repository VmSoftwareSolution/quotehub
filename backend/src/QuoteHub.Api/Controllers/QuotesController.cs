using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using QuoteHub.Api.Extensions;
using QuoteHub.Api.Models;
using QuoteHub.Api.Policies;
using QuoteHub.Application.Abstractions.Messaging;
using QuoteHub.Application.Common.Pagination;
using QuoteHub.Application.Common.Responses;
using QuoteHub.Application.Features.Quotes.ApproveQuote.Commands;
using QuoteHub.Application.Features.Quotes.ApproveQuote.Dtos;
using QuoteHub.Application.Features.Quotes.ChangeQuoteStatus.Commands;
using QuoteHub.Application.Features.Quotes.ChangeQuoteStatus.Dtos;
using QuoteHub.Application.Features.Quotes.CreateQuote.Commands;
using QuoteHub.Application.Features.Quotes.CreateQuote.Dtos;
using QuoteHub.Application.Features.Quotes.DownloadQuotePdf.Commands;
using QuoteHub.Application.Features.Quotes.DownloadQuotePdf.Dtos;
using QuoteHub.Application.Features.Quotes.GetPaymentAttachment.Queries;
using QuoteHub.Application.Features.Quotes.GetQuote.Dtos;
using QuoteHub.Application.Features.Quotes.GetQuote.Queries;
using QuoteHub.Application.Features.Quotes.ListQuotes.Dtos;
using QuoteHub.Application.Features.Quotes.ListQuotes.Queries;
using QuoteHub.Application.Features.Quotes.PreviewQuote.Dtos;
using QuoteHub.Application.Features.Quotes.PreviewQuote.Queries;
using QuoteHub.Application.Features.Quotes.RegisterPayment.Commands;
using QuoteHub.Application.Features.Quotes.RegisterPayment.Dtos;
using QuoteHub.Application.Features.Quotes.UpdateQuote.Commands;
using QuoteHub.Application.Features.Quotes.UpdateQuote.Dtos;

namespace QuoteHub.Api.Controllers;

[Route("api/tenants/{tenantId:guid}/quotes")]
[Tags("Quotes")]
[Authorize(Policy = AuthorizationPolicies.TenantMember)]
public sealed class QuotesController(ISender sender) : ApiControllerBase(sender)
{
    public const string IdempotencyKeyHeader = "Idempotency-Key";
    private const long _paymentFormMaxBytes = 30 * 1024 * 1024;

    [HttpPost]
    [EndpointSummary("Crear una cuenta de cobro")]
    [EndpointDescription(
        "Crea la cuenta de cobro en estado `created` con el siguiente consecutivo del espacio de trabajo. Exige el perfil de " +
        "cobro configurado y un cliente y un motivo activos. Con el header `Idempotency-Key` (uuid) una solicitud repetida " +
        "devuelve la cuenta ya creada en vez de duplicarla. Disponible para cualquier usuario activo del espacio de trabajo.")]
    [ProducesResponseType<ResultDto<CreateQuoteResponseDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType<HttpValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<Created<ResultDto<CreateQuoteResponseDto>>> Create(
        Guid tenantId, [FromHeader(Name = IdempotencyKeyHeader)] Guid? idempotencyKey, CreateQuoteRequestDto request, CancellationToken cancellationToken)
        => TypedResults.Created((string?)null, await Sender.Send(new CreateQuoteCommand(tenantId, User.GetIdentityId(), idempotencyKey, request), cancellationToken));

    [HttpGet]
    [EndpointSummary("Listar cuentas de cobro")]
    [EndpointDescription(
        "Lista paginada con cliente, motivo, valor, abonado, saldo y estado. Filtros opcionales: `search` (número, cliente o " +
        "concepto), `status` y `client_id`. Orden con `sort_by` (`number`, `issue_date`, `client`, `amount`, `status`, " +
        "`created_at`; por defecto `number` desc) y `sort_order`. Disponible para cualquier usuario activo del espacio de trabajo.")]
    [ProducesResponseType<ResultDto<PagedResultDto<QuoteSummaryDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType<HttpValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<Ok<ResultDto<PagedResultDto<QuoteSummaryDto>>>> List(
        Guid tenantId, [FromQuery] ListQuotesRequestDto request, CancellationToken cancellationToken)
        => TypedResults.Ok(await Sender.Send(new ListQuotesQuery(tenantId, request), cancellationToken));

    [HttpGet("{quoteId:guid}")]
    [EndpointSummary("Consultar una cuenta de cobro")]
    [EndpointDescription(
        "Detalle con abonos, historial de estados, `version` para el control de concurrencia y las acciones que el usuario " +
        "actual puede hacer ya (`allowed_transitions`, `can_edit`, `can_preview`, `can_download`, `can_register_payment`). " +
        "Disponible para cualquier usuario activo del espacio de trabajo.")]
    [ProducesResponseType<ResultDto<QuoteDetailDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<Ok<ResultDto<QuoteDetailDto>>> Get(Guid tenantId, Guid quoteId, CancellationToken cancellationToken)
        => TypedResults.Ok(await Sender.Send(new GetQuoteQuery(tenantId, quoteId, User.GetIdentityId()), cancellationToken));

    [HttpPut("{quoteId:guid}")]
    [EndpointSummary("Editar una cuenta de cobro")]
    [EndpointDescription(
        "Actualiza el contenido mientras está `created` o `in_review`. Exige la `version` leída: si otra persona la cambió " +
        "antes, responde 409 `quote.concurrency_conflict`. Disponible para cualquier usuario activo del espacio de trabajo.")]
    [ProducesResponseType<ResultDto<UpdateQuoteResponseDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<HttpValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<Ok<ResultDto<UpdateQuoteResponseDto>>> Update(
        Guid tenantId, Guid quoteId, UpdateQuoteRequestDto request, CancellationToken cancellationToken)
        => TypedResults.Ok(await Sender.Send(new UpdateQuoteCommand(tenantId, quoteId, User.GetIdentityId(), request), cancellationToken));

    [HttpPost("{quoteId:guid}/status")]
    [EndpointSummary("Cambiar el estado de una cuenta de cobro")]
    [EndpointDescription(
        "Cambios manuales permitidos: created → in_review; in_review → created (devolver); downloaded → sent; sent → " +
        "pending_payment; y anular (cancelled) desde created, in_review, downloaded, sent o pending_payment. `downloaded` solo " +
        "se alcanza descargando el PDF y `partially_paid`/`paid` registrando abonos; `paid` y `cancelled` son finales. Exige " +
        "la `version` leída. Disponible para cualquier usuario activo del espacio de trabajo.")]
    [ProducesResponseType<ResultDto<ChangeQuoteStatusResponseDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<HttpValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<Ok<ResultDto<ChangeQuoteStatusResponseDto>>> ChangeStatus(
        Guid tenantId, Guid quoteId, ChangeQuoteStatusRequestDto request, CancellationToken cancellationToken)
        => TypedResults.Ok(await Sender.Send(new ChangeQuoteStatusCommand(tenantId, quoteId, User.GetIdentityId(), request), cancellationToken));

    [HttpPost("{quoteId:guid}/approve")]
    [EndpointSummary("Aprobar una cuenta de cobro")]
    [EndpointDescription(
        "Aprueba una cuenta de cobro en revisión: genera el PDF definitivo, lo guarda en el almacenamiento y la deja lista " +
        "para descargar. Requiere el rol supervisor o admin, salvo que el espacio de trabajo no exija aprobación. Exige la " +
        "`version` vigente: si alguien la cambió antes, responde 409 `quote.concurrency_conflict`.")]
    [ProducesResponseType<ResultDto<ApproveQuoteResponseDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<HttpValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<Ok<ResultDto<ApproveQuoteResponseDto>>> Approve(
        Guid tenantId, Guid quoteId, ApproveQuoteRequestDto request, CancellationToken cancellationToken)
        => TypedResults.Ok(await Sender.Send(new ApproveQuoteCommand(tenantId, quoteId, User.GetIdentityId(), request), cancellationToken));

    [HttpPost("{quoteId:guid}/payments")]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(_paymentFormMaxBytes)]
    [RequestFormLimits(MultipartBodyLengthLimit = _paymentFormMaxBytes)]
    [EndpointSummary("Registrar un abono")]
    [EndpointDescription(
        "Registra un abono con sus comprobantes (`attachments`: de 1 a 5 archivos JPG, PNG, WEBP o PDF de máximo 5 MB cada uno) en un formulario multipart con " +
        "`amount`, `paid_on`, `note` y `version`. Solo se permite desde que el PDF se descargó; la suma de abonos deja la " +
        "cuenta abonada o pagada. Con el header `Idempotency-Key` repetir el envío no duplica el abono.")]
    [ProducesResponseType<ResultDto<RegisterPaymentResponseDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType<HttpValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<Created<ResultDto<RegisterPaymentResponseDto>>> RegisterPayment(
        Guid tenantId, Guid quoteId, [FromHeader(Name = IdempotencyKeyHeader)] Guid? idempotencyKey, [FromForm] RegisterPaymentFormDto request,
        CancellationToken cancellationToken)
        => TypedResults.Created((string?)null, await Sender.Send(
            new RegisterPaymentCommand(tenantId, quoteId, User.GetIdentityId(), idempotencyKey, await request.ToRequestDtoAsync(cancellationToken)),
            cancellationToken));

    [HttpGet("{quoteId:guid}/payments/{paymentId:guid}/attachments/{attachmentId:guid}")]
    [EndpointSummary("Descargar un adjunto de un abono")]
    [EndpointDescription("Devuelve un archivo adjunto al abono (comprobante). Disponible para cualquier usuario activo del espacio de trabajo.")]
    [ProducesResponseType<FileContentResult>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<FileContentHttpResult> PaymentAttachment(
        Guid tenantId, Guid quoteId, Guid paymentId, Guid attachmentId, CancellationToken cancellationToken)
        => (await Sender.Send(new GetPaymentAttachmentQuery(tenantId, quoteId, paymentId, attachmentId), cancellationToken)).ToFileResult();

    [HttpGet("{quoteId:guid}/preview")]
    [EndpointSummary("Vista previa de la cuenta de cobro")]
    [EndpointDescription(
        "Páginas del documento como imágenes PNG (base64 en `pages`) con marca de agua BORRADOR, para verlas dentro de la " +
        "aplicación sin entregar el PDF. No cambia el estado. Solo mientras la cuenta está `created` o `in_review`. " +
        "Disponible para cualquier usuario activo del espacio de trabajo.")]
    [ProducesResponseType<ResultDto<QuotePreviewDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<Ok<ResultDto<QuotePreviewDto>>> Preview(Guid tenantId, Guid quoteId, CancellationToken cancellationToken)
        => TypedResults.Ok(await Sender.Send(new PreviewQuoteQuery(tenantId, quoteId), cancellationToken));

    [HttpPost("{quoteId:guid}/download")]
    [Produces(FileResultExtensions.PdfContentType, "application/json")]
    [EndpointSummary("Descargar el PDF definitivo")]
    [EndpointDescription(
        "En `in_review` genera el PDF definitivo, lo congela y pasa la cuenta a `downloaded` (exige la `version` leída; si el " +
        "espacio de trabajo exige aprobación, solo admin o supervisor). En estados posteriores devuelve el mismo PDF guardado. " +
        "Disponible para cualquier usuario activo del espacio de trabajo.")]
    [ProducesResponseType<FileContentResult>(StatusCodes.Status200OK, FileResultExtensions.PdfContentType)]
    [ProducesResponseType<HttpValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<FileContentHttpResult> Download(
        Guid tenantId, Guid quoteId, DownloadQuotePdfRequestDto request, CancellationToken cancellationToken)
        => (await Sender.Send(new DownloadQuotePdfCommand(tenantId, quoteId, User.GetIdentityId(), request), cancellationToken)).ToFileResult();
}
