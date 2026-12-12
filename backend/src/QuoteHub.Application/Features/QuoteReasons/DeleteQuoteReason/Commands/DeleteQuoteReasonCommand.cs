using QuoteHub.Application.Abstractions.Messaging;
using QuoteHub.Application.Common.Responses;
using QuoteHub.Application.Features.QuoteReasons.DeleteQuoteReason.Dtos;

namespace QuoteHub.Application.Features.QuoteReasons.DeleteQuoteReason.Commands;

public sealed record DeleteQuoteReasonCommand(Guid TenantId, Guid QuoteReasonId) : IRequest<ResultDto<DeleteQuoteReasonResponseDto>>;
