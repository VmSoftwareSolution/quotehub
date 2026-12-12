using QuoteHub.Application.Abstractions.Messaging;
using QuoteHub.Application.Common.Responses;
using QuoteHub.Application.Features.QuoteReasons.UpdateQuoteReason.Dtos;

namespace QuoteHub.Application.Features.QuoteReasons.UpdateQuoteReason.Commands;

public sealed record UpdateQuoteReasonCommand(Guid TenantId, Guid QuoteReasonId, UpdateQuoteReasonRequestDto QuoteReason)
    : IRequest<ResultDto<UpdateQuoteReasonResponseDto>>;
