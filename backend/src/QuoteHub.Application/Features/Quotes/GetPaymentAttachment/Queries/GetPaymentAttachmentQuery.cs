using QuoteHub.Application.Abstractions.Messaging;
using QuoteHub.Application.Features.Quotes.Shared.Dtos;

namespace QuoteHub.Application.Features.Quotes.GetPaymentAttachment.Queries;

public sealed record GetPaymentAttachmentQuery(Guid TenantId, Guid QuoteId, Guid PaymentId, Guid AttachmentId) : IRequest<QuoteFileDto>;
