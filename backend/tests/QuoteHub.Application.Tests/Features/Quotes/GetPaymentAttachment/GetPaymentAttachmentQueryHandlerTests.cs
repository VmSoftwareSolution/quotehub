using NSubstitute;
using QuoteHub.Application.Features.Quotes.GetPaymentAttachment.Queries;
using QuoteHub.Application.Interfaces;
using QuoteHub.Domain.Entities;
using QuoteHub.Domain.Enums;
using QuoteHub.Domain.Exceptions;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Tests.Features.Quotes.GetPaymentAttachment;

public class GetPaymentAttachmentQueryHandlerTests
{
    private readonly IQuoteRepository _quoteRepository = Substitute.For<IQuoteRepository>();
    private readonly IFileStorage _fileStorage = Substitute.For<IFileStorage>();
    private readonly QuoteEntity _quote = QuoteEntities.WithPayment(QuoteStatus.PartiallyPaid, 100_000m);
    private readonly QuotePaymentAttachmentEntity _attachment;
    private readonly GetPaymentAttachmentQueryHandler _handler;

    public GetPaymentAttachmentQueryHandlerTests()
    {
        var payment = _quote.Payments.Single();
        _attachment = new QuotePaymentAttachmentEntity
        {
            Id = Guid.NewGuid(),
            PaymentId = payment.Id,
            FileName = "soporte.png",
            StorageKey = "tenants/t/quotes/q/payments/p/a.png",
            ContentType = "image/png",
            SizeBytes = 3,
            CreatedAt = QuoteEntities.Now,
        };
        payment.Attachments.Add(_attachment);
        _quoteRepository.FindByIdAsync(QuoteEntities.TenantId, _quote.Id, Arg.Any<CancellationToken>()).Returns(_quote);
        _fileStorage.DownloadAsync(_attachment.StorageKey, Arg.Any<CancellationToken>()).Returns([1, 2, 3]);
        _handler = new GetPaymentAttachmentQueryHandler(_quoteRepository, _fileStorage);
    }

    [Fact]
    public async Task Handle_ExistingAttachment_ReturnsFileFromStorage()
    {
        var file = await _handler.Handle(
            new GetPaymentAttachmentQuery(QuoteEntities.TenantId, _quote.Id, _attachment.PaymentId, _attachment.Id), CancellationToken.None);

        Assert.Equal("soporte.png", file.FileName);
        Assert.Equal("image/png", file.ContentType);
        Assert.Equal([1, 2, 3], file.Content);
    }

    [Fact]
    public async Task Handle_UnknownAttachment_ThrowsNotFound()
    {
        var exception = await Assert.ThrowsAsync<NotFoundException>(() => _handler.Handle(
            new GetPaymentAttachmentQuery(QuoteEntities.TenantId, _quote.Id, _attachment.PaymentId, Guid.NewGuid()), CancellationToken.None));

        Assert.Equal(ErrorCode.QuotePaymentAttachmentNotFound, exception.Code);
    }

    [Fact]
    public async Task Handle_UnknownPayment_ThrowsNotFound()
    {
        var exception = await Assert.ThrowsAsync<NotFoundException>(() => _handler.Handle(
            new GetPaymentAttachmentQuery(QuoteEntities.TenantId, _quote.Id, Guid.NewGuid(), _attachment.Id), CancellationToken.None));

        Assert.Equal(ErrorCode.QuotePaymentNotFound, exception.Code);
    }
}
