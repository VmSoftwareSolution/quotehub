using QuoteHub.Application.Abstractions.Messaging;
using QuoteHub.Application.Common.Responses;
using QuoteHub.Application.Features.QuoteReasons.CreateQuoteReason.Dtos;

namespace QuoteHub.Application.Features.QuoteReasons.CreateQuoteReason.Commands;

public sealed record CreateQuoteReasonCommand(Guid TenantId, CreateQuoteReasonRequestDto QuoteReason)
    : IRequest<ResultDto<CreateQuoteReasonResponseDto>>;
