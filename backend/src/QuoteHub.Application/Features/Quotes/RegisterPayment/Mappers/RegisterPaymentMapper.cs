using QuoteHub.Application.Common.Responses;
using QuoteHub.Application.Common.Storage;
using QuoteHub.Application.Features.Quotes.RegisterPayment.Dtos;
using QuoteHub.Application.Features.Quotes.Shared.Mappers;
using QuoteHub.Application.Validation;
using QuoteHub.Domain.Entities;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Features.Quotes.RegisterPayment.Mappers;

public static class RegisterPaymentMapper
{
    private const int _maxFileNameLength = 150;

    public static QuotePaymentEntity AddPayment(
        this QuoteEntity quote, RegisterPaymentRequestDto dto, Guid? idempotencyKey, TenantUserEntity actor, DateTimeOffset now)
    {
        var paymentId = Guid.CreateVersion7(now);
        var payment = new QuotePaymentEntity
        {
            Id = paymentId,
            QuoteId = quote.Id,
            Amount = dto.Amount,
            PaidOn = dto.PaidOn,
            Note = QuoteChangeMapper.NullIfBlank(dto.Note),
            RegisteredByUserId = actor.Id,
            RegisteredBy = actor.FullName,
            Attachments = dto.Attachments.Select(attachment => attachment.ToAttachmentEntity(quote, paymentId, now)).ToList(),
            IdempotencyKey = idempotencyKey,
            CreatedAt = now,
        };
        quote.Payments.Add(payment);

        var status = QuoteStatusFlow.StatusAfterPayments(quote.Amount, quote.PaidAmount());
        if (status == quote.Status)
        {
            quote.Touch(now);
        }
        else
        {
            quote.MoveTo(status, actor, null, now);
        }

        return payment;
    }

    private static QuotePaymentAttachmentEntity ToAttachmentEntity(this PaymentAttachmentDto attachment, QuoteEntity quote, Guid paymentId, DateTimeOffset now)
    {
        var attachmentId = Guid.CreateVersion7(now);
        var extension = FileSignatures.ExtensionFor(attachment.ContentType);

        return new QuotePaymentAttachmentEntity
        {
            Id = attachmentId,
            PaymentId = paymentId,
            FileName = SafeFileName(attachment.FileName, extension),
            StorageKey = StorageKeys.PaymentAttachment(quote.TenantId, quote.Id, paymentId, attachmentId, extension),
            ContentType = attachment.ContentType.ToLowerInvariant(),
            SizeBytes = attachment.Content.LongLength,
            CreatedAt = now,
        };
    }

    private static string SafeFileName(string fileName, string extension)
    {
        var name = Path.GetFileName(fileName.Trim());
        var safeName = string.IsNullOrWhiteSpace(name) ? $"comprobante{extension}" : name;
        return safeName.Length <= _maxFileNameLength ? safeName : safeName[^_maxFileNameLength..];
    }

    public static ResultDto<RegisterPaymentResponseDto> ToResult(QuoteEntity quote, QuotePaymentEntity payment) =>
        ResultDto<RegisterPaymentResponseDto>.Success(
            new RegisterPaymentResponseDto(quote.Id, payment.Id, quote.Status),
            Message.QuotePaymentRegistered);
}
