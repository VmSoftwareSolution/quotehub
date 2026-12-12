using QuoteHub.Application.Abstractions.Messaging;
using QuoteHub.Application.Common.Responses;
using QuoteHub.Application.Features.Quotes.RegisterPayment.Dtos;

namespace QuoteHub.Application.Features.Quotes.RegisterPayment.Commands;

public sealed record RegisterPaymentCommand(Guid TenantId, Guid QuoteId, string IdentityId, Guid? IdempotencyKey, RegisterPaymentRequestDto Payment)
    : IRequest<ResultDto<RegisterPaymentResponseDto>>;
