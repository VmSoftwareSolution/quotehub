using QuoteHub.Application.Features.Quotes.RegisterPayment.Commands;
using QuoteHub.Application.Features.Quotes.RegisterPayment.Dtos;

namespace QuoteHub.Application.Tests.Features.Quotes.RegisterPayment;

public static class RegisterPaymentCommands
{
    public static readonly byte[] Png = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 0x00, 0x01];
    public static readonly byte[] Pdf = [0x25, 0x50, 0x44, 0x46, 0x2D, 0x31, 0x2E, 0x37];

    public static PaymentAttachmentDto Attachment(string fileName = "transferencia.png", string contentType = "image/png", byte[]? content = null) => new()
    {
        FileName = fileName,
        ContentType = contentType,
        Content = content ?? Png,
    };

    public static RegisterPaymentCommand For(Guid quoteId, int version, decimal amount = 500_000m, params PaymentAttachmentDto[] attachments) =>
        new(QuoteEntities.TenantId, quoteId, QuoteEntities.IdentityId, null, new RegisterPaymentRequestDto
        {
            Amount = amount,
            PaidOn = new DateOnly(2026, 12, 10),
            Note = " Transferencia Bancolombia ",
            Version = version,
            Attachments = attachments.Length > 0 ? attachments : [Attachment()],
        });
}
