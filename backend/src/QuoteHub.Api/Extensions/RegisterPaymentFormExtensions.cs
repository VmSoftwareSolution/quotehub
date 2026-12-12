using QuoteHub.Api.Models;
using QuoteHub.Application.Features.Quotes.RegisterPayment.Dtos;

namespace QuoteHub.Api.Extensions;

public static class RegisterPaymentFormExtensions
{
    public static async Task<RegisterPaymentRequestDto> ToRequestDtoAsync(this RegisterPaymentFormDto form, CancellationToken cancellationToken) => new()
    {
        Amount = form.Amount,
        PaidOn = form.PaidOn,
        Note = form.Note,
        Version = form.Version,
        Attachments = await ToAttachmentDtosAsync(form.Attachments ?? [], cancellationToken),
    };

    private static async Task<IReadOnlyList<PaymentAttachmentDto>> ToAttachmentDtosAsync(
        IReadOnlyList<IFormFile> files, CancellationToken cancellationToken)
    {
        var attachments = new List<PaymentAttachmentDto>(files.Count);
        foreach (var file in files)
        {
            attachments.Add(await file.ToAttachmentDtoAsync(cancellationToken));
        }

        return attachments;
    }

    private static async Task<PaymentAttachmentDto> ToAttachmentDtoAsync(this IFormFile file, CancellationToken cancellationToken)
    {
        using var buffer = new MemoryStream();
        await file.CopyToAsync(buffer, cancellationToken);

        return new PaymentAttachmentDto
        {
            FileName = file.FileName,
            ContentType = file.ContentType,
            Content = buffer.ToArray(),
        };
    }
}
