using FluentValidation;
using QuoteHub.Application.Features.Quotes.RegisterPayment.Commands;
using QuoteHub.Application.Validation;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Features.Quotes.RegisterPayment.Validators;

public sealed class RegisterPaymentCommandValidator : AbstractValidator<RegisterPaymentCommand>
{
    public RegisterPaymentCommandValidator(TimeProvider timeProvider)
    {
        RuleFor(x => x.Payment.Amount).ValidQuoteAmount(Message.QuotePaymentAmountInvalid);
        RuleFor(x => x.Payment.PaidOn)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage(Message.QuotePaymentDateRequired)
            .Must(paidOn => paidOn <= DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime))
            .WithMessage(Message.QuotePaymentDateInFuture);
        RuleFor(x => x.Payment.Note).ValidNote();
        RuleFor(x => x.Payment.Version).ValidVersion();
        RuleFor(x => x.Payment.Attachments)
            .NotEmpty().WithMessage(Message.QuotePaymentAttachmentsRequired)
            .Must(attachments => attachments.Count <= FileSignatures.MaxAttachmentsPerPayment).WithMessage(Message.QuotePaymentAttachmentsTooMany);
        RuleForEach(x => x.Payment.Attachments)
            .Cascade(CascadeMode.Stop)
            .Must(attachment => attachment.Content.Length > 0).WithMessage(Message.QuotePaymentAttachmentEmpty)
            .Must(attachment => attachment.Content.Length <= FileSignatures.MaxAttachmentSizeBytes).WithMessage(Message.QuotePaymentAttachmentTooLarge)
            .Must(attachment => FileSignatures.IsAllowedAttachment(attachment.ContentType, attachment.Content))
            .WithMessage(Message.QuotePaymentAttachmentTypeInvalid);
    }
}
