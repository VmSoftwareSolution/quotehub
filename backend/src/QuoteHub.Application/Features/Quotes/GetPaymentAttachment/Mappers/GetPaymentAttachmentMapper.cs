using QuoteHub.Application.Features.Quotes.Shared.Dtos;
using QuoteHub.Domain.Entities;

namespace QuoteHub.Application.Features.Quotes.GetPaymentAttachment.Mappers;

public static class GetPaymentAttachmentMapper
{
    public static QuoteFileDto ToFile(this QuotePaymentAttachmentEntity attachment, byte[] content) =>
        new(attachment.FileName, attachment.ContentType, content);
}
