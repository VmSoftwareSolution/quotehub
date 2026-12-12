using QuoteHub.Application.Abstractions.Messaging;
using QuoteHub.Application.Features.Quotes.GetPaymentAttachment.Mappers;
using QuoteHub.Application.Features.Quotes.Shared.Dtos;
using QuoteHub.Application.Interfaces;
using QuoteHub.Domain.Entities;
using QuoteHub.Domain.Exceptions;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Features.Quotes.GetPaymentAttachment.Queries;

public sealed class GetPaymentAttachmentQueryHandler(IQuoteRepository quoteRepository, IFileStorage fileStorage)
    : IRequestHandler<GetPaymentAttachmentQuery, QuoteFileDto>
{
    private readonly IQuoteRepository _quoteRepository = quoteRepository;
    private readonly IFileStorage _fileStorage = fileStorage;

    public async Task<QuoteFileDto> Handle(GetPaymentAttachmentQuery request, CancellationToken cancellationToken)
    {
        var quote = await GetQuoteAsync(request.TenantId, request.QuoteId, cancellationToken);
        var payment = GetPayment(quote, request.PaymentId);
        var attachment = GetAttachment(payment, request.AttachmentId);

        var content = await _fileStorage.DownloadAsync(attachment.StorageKey, cancellationToken);

        return attachment.ToFile(content);
    }

    private async Task<QuoteEntity> GetQuoteAsync(Guid tenantId, Guid quoteId, CancellationToken cancellationToken) =>
        await _quoteRepository.FindByIdAsync(tenantId, quoteId, cancellationToken)
            ?? throw new NotFoundException(ErrorCode.QuoteNotFound, Message.QuoteNotFound);

    private static QuotePaymentEntity GetPayment(QuoteEntity quote, Guid paymentId) =>
        quote.Payments.SingleOrDefault(p => p.Id == paymentId)
            ?? throw new NotFoundException(ErrorCode.QuotePaymentNotFound, Message.QuotePaymentNotFound);

    private static QuotePaymentAttachmentEntity GetAttachment(QuotePaymentEntity payment, Guid attachmentId) =>
        payment.Attachments.SingleOrDefault(a => a.Id == attachmentId)
            ?? throw new NotFoundException(ErrorCode.QuotePaymentAttachmentNotFound, Message.QuotePaymentAttachmentNotFound);
}
