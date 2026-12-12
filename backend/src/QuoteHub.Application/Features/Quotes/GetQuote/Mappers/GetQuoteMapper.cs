using QuoteHub.Application.Common.Formatting;
using QuoteHub.Application.Common.Responses;
using QuoteHub.Application.Features.Quotes.GetQuote.Dtos;
using QuoteHub.Application.Features.Quotes.Shared.Mappers;
using QuoteHub.Application.Validation;
using QuoteHub.Domain.Entities;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Features.Quotes.GetQuote.Mappers;

public static class GetQuoteMapper
{
    public static ResultDto<QuoteDetailDto> ToResult(this QuoteEntity quote, ClientEntity client, QuoteReasonEntity quoteReason, bool isReviewer) =>
        ResultDto<QuoteDetailDto>.Success(ToQuoteDetail(quote, client, quoteReason, isReviewer), Message.QuoteRetrieved);

    private static QuoteDetailDto ToQuoteDetail(QuoteEntity quote, ClientEntity client, QuoteReasonEntity quoteReason, bool isReviewer) => new()
    {
        Id = quote.Id,
        TenantId = quote.TenantId,
        Number = quote.Number,
        Version = quote.Version,
        Status = quote.Status,
        Client = new QuoteClientDto
        {
            Id = client.Id,
            Name = client.Name,
            DocumentType = client.DocumentType,
            DocumentNumber = client.DocumentNumber,
            VerificationDigit = client.VerificationDigit,
            City = client.City,
            IsActive = client.IsActive,
        },
        QuoteReason = new QuoteReasonRefDto
        {
            Id = quoteReason.Id,
            Name = quoteReason.Name,
            Abbreviation = quoteReason.Abbreviation,
            IsActive = quoteReason.IsActive,
        },
        IssueCity = quote.IssueCity,
        IssueDate = quote.IssueDate,
        Amount = quote.Amount,
        AmountInWords = AmountInWords.ToPesos(quote.Amount),
        Description = quote.Description,
        PeriodStart = quote.PeriodStart,
        PeriodEnd = quote.PeriodEnd,
        ContractReference = quote.ContractReference,
        WithholdingOption = quote.WithholdingOption,
        PaidAmount = quote.PaidAmount(),
        Balance = quote.Balance(),
        Payments = quote.Payments.OrderBy(p => p.PaidOn).ThenBy(p => p.CreatedAt).Select(ToPayment).ToList(),
        StatusHistory = quote.StatusChanges.OrderBy(c => c.ChangedAt).ThenBy(c => c.Id).Select(ToStatusChange).ToList(),
        AllowedTransitions = QuoteStatusFlow.ManualTargets(quote.Status, isReviewer),
        CanEdit = QuoteStatusFlow.CanEdit(quote.Status, isReviewer),
        CanPreview = QuoteStatusFlow.CanPreview(quote.Status),
        CanApprove = QuoteStatusFlow.CanApprove(quote.Status, isReviewer),
        CanDownload = QuoteStatusFlow.IsFrozen(quote.Status),
        CanRegisterPayment = QuoteStatusFlow.AcceptsPayments(quote.Status),
        CreatedAt = quote.CreatedAt,
        UpdatedAt = quote.UpdatedAt,
    };

    private static QuotePaymentDto ToPayment(QuotePaymentEntity payment) => new()
    {
        Id = payment.Id,
        Amount = payment.Amount,
        PaidOn = payment.PaidOn,
        Note = payment.Note,
        RegisteredBy = payment.RegisteredBy,
        Attachments = payment.Attachments.OrderBy(a => a.FileName, StringComparer.OrdinalIgnoreCase).ThenBy(a => a.Id).Select(ToAttachment).ToList(),
        CreatedAt = payment.CreatedAt,
    };

    private static QuotePaymentAttachmentDto ToAttachment(QuotePaymentAttachmentEntity attachment) => new()
    {
        Id = attachment.Id,
        FileName = attachment.FileName,
        ContentType = attachment.ContentType,
        SizeBytes = attachment.SizeBytes,
    };

    private static QuoteStatusChangeDto ToStatusChange(QuoteStatusChangeEntity change) => new()
    {
        FromStatus = change.FromStatus,
        ToStatus = change.ToStatus,
        Note = change.Note,
        ChangedBy = change.ChangedBy,
        ChangedAt = change.ChangedAt,
    };
}
