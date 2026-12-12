using QuoteHub.Domain.Enums;

namespace QuoteHub.Application.Features.Quotes.RegisterPayment.Dtos;

public sealed record RegisterPaymentResponseDto(Guid QuoteId, Guid PaymentId, QuoteStatus Status);
