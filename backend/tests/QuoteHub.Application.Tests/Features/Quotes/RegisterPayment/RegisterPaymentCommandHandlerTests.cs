using NSubstitute;
using NSubstitute.ExceptionExtensions;
using QuoteHub.Application.Features.Quotes.RegisterPayment.Commands;
using QuoteHub.Application.Interfaces;
using QuoteHub.Domain.Entities;
using QuoteHub.Domain.Enums;
using QuoteHub.Domain.Exceptions;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Tests.Features.Quotes.RegisterPayment;

public class RegisterPaymentCommandHandlerTests
{
    private readonly IQuoteRepository _quoteRepository = Substitute.For<IQuoteRepository>();
    private readonly ITenantUserRepository _userRepository = Substitute.For<ITenantUserRepository>();
    private readonly IFileStorage _fileStorage = Substitute.For<IFileStorage>();
    private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();
    private readonly TimeProvider _timeProvider = Substitute.For<TimeProvider>();
    private readonly QuoteEntity _quote = QuoteEntities.In(QuoteStatus.Downloaded);
    private readonly RegisterPaymentCommandHandler _handler;

    public RegisterPaymentCommandHandlerTests()
    {
        _timeProvider.GetUtcNow().Returns(QuoteEntities.Now);
        _quoteRepository.FindByIdAsync(QuoteEntities.TenantId, _quote.Id, Arg.Any<CancellationToken>()).Returns(_quote);
        _userRepository.FindActiveByIdentityAsync(QuoteEntities.TenantId, QuoteEntities.IdentityId, Arg.Any<CancellationToken>())
            .Returns(QuoteEntities.Seller());
        _handler = new RegisterPaymentCommandHandler(_quoteRepository, _userRepository, _fileStorage, _unitOfWork, _timeProvider);
    }

    [Fact]
    public async Task Handle_PartialPaymentWithTwoAttachments_StoresEachFileAndMarksPartiallyPaid()
    {
        var command = RegisterPaymentCommands.For(_quote.Id, _quote.Version, 500_000m,
            RegisterPaymentCommands.Attachment("soporte.png"),
            RegisterPaymentCommands.Attachment("../../extracto.pdf", "application/pdf", RegisterPaymentCommands.Pdf));

        var result = await _handler.Handle(command, CancellationToken.None);

        Assert.Equal(Message.QuotePaymentRegistered, result.Message);
        Assert.Equal(QuoteStatus.PartiallyPaid, _quote.Status);
        var payment = Assert.Single(_quote.Payments);
        Assert.Equal("Transferencia Bancolombia", payment.Note);
        Assert.Collection(payment.Attachments,
            first =>
            {
                Assert.Equal("soporte.png", first.FileName);
                Assert.Equal("image/png", first.ContentType);
                Assert.Equal($"tenants/{_quote.TenantId}/quotes/{_quote.Id}/payments/{payment.Id}/{first.Id}.png", first.StorageKey);
            },
            second =>
            {
                Assert.Equal("extracto.pdf", second.FileName);
                Assert.EndsWith(".pdf", second.StorageKey);
                Assert.Equal(RegisterPaymentCommands.Pdf.Length, second.SizeBytes);
            });
        await _fileStorage.Received(1).UploadAsync(payment.Attachments[0].StorageKey, RegisterPaymentCommands.Png, "image/png", Arg.Any<CancellationToken>());
        await _fileStorage.Received(1).UploadAsync(payment.Attachments[1].StorageKey, RegisterPaymentCommands.Pdf, "application/pdf", Arg.Any<CancellationToken>());
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_FullBalance_MarksPaid()
    {
        await _handler.Handle(RegisterPaymentCommands.For(_quote.Id, _quote.Version, _quote.Amount), CancellationToken.None);

        Assert.Equal(QuoteStatus.Paid, _quote.Status);
    }

    [Fact]
    public async Task Handle_DatabaseFails_DeletesEveryUploadedFileAndRethrows()
    {
        _unitOfWork.SaveChangesAsync(Arg.Any<CancellationToken>()).ThrowsAsync(new InvalidOperationException("db down"));
        var command = RegisterPaymentCommands.For(_quote.Id, _quote.Version, 500_000m,
            RegisterPaymentCommands.Attachment("a.png"), RegisterPaymentCommands.Attachment("b.png"));

        await Assert.ThrowsAsync<InvalidOperationException>(() => _handler.Handle(command, CancellationToken.None));

        var keys = _quote.Payments.Single().Attachments.Select(a => a.StorageKey);
        foreach (var key in keys)
        {
            await _fileStorage.Received(1).DeleteAsync(key, CancellationToken.None);
        }
    }

    [Fact]
    public async Task Handle_SecondUploadFails_DeletesOnlyTheFirstAndDoesNotSave()
    {
        var command = RegisterPaymentCommands.For(_quote.Id, _quote.Version, 500_000m,
            RegisterPaymentCommands.Attachment("a.png"), RegisterPaymentCommands.Attachment("b.png"));
        _fileStorage.UploadAsync(Arg.Is<string>(key => key != null), Arg.Any<byte[]>(), Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(Task.CompletedTask, Task.FromException(new IOException("bucket down")));

        await Assert.ThrowsAsync<IOException>(() => _handler.Handle(command, CancellationToken.None));

        var attachments = _quote.Payments.Single().Attachments;
        await _fileStorage.Received(1).DeleteAsync(attachments[0].StorageKey, CancellationToken.None);
        await _fileStorage.DidNotReceive().DeleteAsync(attachments[1].StorageKey, Arg.Any<CancellationToken>());
        await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_RepeatedIdempotencyKey_ReturnsOriginalPaymentWithoutUploading()
    {
        var key = Guid.NewGuid();
        var existing = QuoteEntities.Payment(_quote, 100_000m, key);
        _quote.Payments.Add(existing);
        var command = RegisterPaymentCommands.For(_quote.Id, version: 1) with { IdempotencyKey = key };

        var result = await _handler.Handle(command, CancellationToken.None);

        Assert.Equal(existing.Id, result.Results.PaymentId);
        Assert.Single(_quote.Payments);
        await _fileStorage.DidNotReceiveWithAnyArgs().UploadAsync(default!, default!, default!, default);
    }

    [Theory]
    [InlineData(QuoteStatus.Created)]
    [InlineData(QuoteStatus.InReview)]
    [InlineData(QuoteStatus.Approved)]
    [InlineData(QuoteStatus.Paid)]
    [InlineData(QuoteStatus.Cancelled)]
    public async Task Handle_StatusWithoutPayments_ThrowsConflictWithoutUploading(QuoteStatus status)
    {
        _quote.Status = status;

        var exception = await Assert.ThrowsAsync<ConflictException>(
            () => _handler.Handle(RegisterPaymentCommands.For(_quote.Id, _quote.Version), CancellationToken.None));

        Assert.Equal(ErrorCode.QuotePaymentNotAllowed, exception.Code);
        await _fileStorage.DidNotReceiveWithAnyArgs().UploadAsync(default!, default!, default!, default);
    }

    [Fact]
    public async Task Handle_AmountAboveBalance_ThrowsConflict()
    {
        var exception = await Assert.ThrowsAsync<ConflictException>(
            () => _handler.Handle(RegisterPaymentCommands.For(_quote.Id, _quote.Version, _quote.Amount + 1), CancellationToken.None));

        Assert.Equal(ErrorCode.QuotePaymentExceedsBalance, exception.Code);
    }

    [Fact]
    public async Task Handle_StaleVersion_ThrowsConcurrencyConflict()
    {
        var exception = await Assert.ThrowsAsync<ConflictException>(
            () => _handler.Handle(RegisterPaymentCommands.For(_quote.Id, version: 1), CancellationToken.None));

        Assert.Equal(ErrorCode.QuoteConcurrencyConflict, exception.Code);
    }
}
