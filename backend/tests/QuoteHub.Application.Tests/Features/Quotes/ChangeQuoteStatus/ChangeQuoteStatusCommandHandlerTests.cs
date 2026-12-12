using NSubstitute;
using QuoteHub.Application.Features.Quotes.ChangeQuoteStatus.Commands;
using QuoteHub.Application.Features.Quotes.ChangeQuoteStatus.Dtos;
using QuoteHub.Application.Interfaces;
using QuoteHub.Domain.Entities;
using QuoteHub.Domain.Enums;
using QuoteHub.Domain.Exceptions;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Tests.Features.Quotes.ChangeQuoteStatus;

public class ChangeQuoteStatusCommandHandlerTests
{
    private readonly IQuoteRepository _quoteRepository = Substitute.For<IQuoteRepository>();
    private readonly ITenantRepository _tenantRepository = Substitute.For<ITenantRepository>();
    private readonly ITenantUserRepository _userRepository = Substitute.For<ITenantUserRepository>();
    private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();
    private readonly TimeProvider _timeProvider = Substitute.For<TimeProvider>();
    private readonly QuoteEntity _quote = QuoteEntities.Created();
    private readonly ChangeQuoteStatusCommandHandler _handler;

    public ChangeQuoteStatusCommandHandlerTests()
    {
        _timeProvider.GetUtcNow().Returns(QuoteEntities.Now);
        _quoteRepository.FindByIdAsync(QuoteEntities.TenantId, _quote.Id, Arg.Any<CancellationToken>()).Returns(_quote);
        _tenantRepository.FindByIdAsync(QuoteEntities.TenantId, Arg.Any<CancellationToken>()).Returns(QuoteEntities.Tenant(requireApprovalForPdf: true));
        ActingAs(UserRole.Vendedor);
        _handler = new ChangeQuoteStatusCommandHandler(_quoteRepository, _tenantRepository, _userRepository, _unitOfWork, _timeProvider);
    }

    private void ActingAs(UserRole role) =>
        _userRepository.FindActiveByIdentityAsync(QuoteEntities.TenantId, QuoteEntities.IdentityId, Arg.Any<CancellationToken>())
            .Returns(QuoteEntities.Seller(role));

    private ChangeQuoteStatusCommand Command(QuoteStatus status, int? version = null, string? note = null) =>
        new(QuoteEntities.TenantId, _quote.Id, QuoteEntities.IdentityId, new ChangeQuoteStatusRequestDto
        {
            Status = status,
            Version = version ?? _quote.Version,
            Note = note,
        });

    [Fact]
    public async Task Handle_CreatedToInReview_MovesStatusRecordsHistoryAndIncrementsVersion()
    {
        var result = await _handler.Handle(Command(QuoteStatus.InReview, note: "  Lista para revisar "), CancellationToken.None);

        Assert.Equal(Message.QuoteStatusChanged, result.Message);
        Assert.Equal(QuoteStatus.InReview, result.Results.Status);
        Assert.Equal(QuoteStatus.InReview, _quote.Status);
        Assert.Equal(2, _quote.Version);
        var change = _quote.StatusChanges[^1];
        Assert.Equal(QuoteStatus.Created, change.FromStatus);
        Assert.Equal(QuoteStatus.InReview, change.ToStatus);
        Assert.Equal("Lista para revisar", change.Note);
        Assert.Equal("Laura Díaz", change.ChangedBy);
        Assert.Equal(QuoteEntities.Now, change.ChangedAt);
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_SupervisorReturnsInReviewToCreated_IsAllowed()
    {
        ActingAs(UserRole.Supervisor);
        _quote.Status = QuoteStatus.InReview;

        await _handler.Handle(Command(QuoteStatus.Created), CancellationToken.None);

        Assert.Equal(QuoteStatus.Created, _quote.Status);
    }

    [Theory]
    [InlineData(QuoteStatus.Paid, QuoteStatus.InReview)]
    [InlineData(QuoteStatus.Paid, QuoteStatus.Cancelled)]
    [InlineData(QuoteStatus.Cancelled, QuoteStatus.Created)]
    [InlineData(QuoteStatus.Created, QuoteStatus.Sent)]
    [InlineData(QuoteStatus.InReview, QuoteStatus.Downloaded)]
    [InlineData(QuoteStatus.InReview, QuoteStatus.Approved)]
    [InlineData(QuoteStatus.Approved, QuoteStatus.Downloaded)]
    [InlineData(QuoteStatus.PendingPayment, QuoteStatus.Paid)]
    [InlineData(QuoteStatus.PartiallyPaid, QuoteStatus.Cancelled)]
    [InlineData(QuoteStatus.Downloaded, QuoteStatus.InReview)]
    public async Task Handle_TransitionOutsideTheFlow_ThrowsConflictWithoutChanges(QuoteStatus from, QuoteStatus to)
    {
        _quote.Status = from;

        var exception = await Assert.ThrowsAsync<ConflictException>(() => _handler.Handle(Command(to), CancellationToken.None));

        Assert.Equal(ErrorCode.QuoteTransitionNotAllowed, exception.Code);
        Assert.Equal(from, _quote.Status);
        await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_StaleVersion_ThrowsConcurrencyConflict()
    {
        var exception = await Assert.ThrowsAsync<ConflictException>(() => _handler.Handle(Command(QuoteStatus.InReview, version: 9), CancellationToken.None));

        Assert.Equal(ErrorCode.QuoteConcurrencyConflict, exception.Code);
        Assert.Equal(QuoteStatus.Created, _quote.Status);
    }

    [Fact]
    public async Task Handle_UnknownQuote_ThrowsNotFound()
    {
        var command = Command(QuoteStatus.InReview) with { QuoteId = Guid.NewGuid() };

        var exception = await Assert.ThrowsAsync<NotFoundException>(() => _handler.Handle(command, CancellationToken.None));

        Assert.Equal(ErrorCode.QuoteNotFound, exception.Code);
    }

    [Fact]
    public async Task Handle_SellerReturnsInReviewToCreated_ThrowsForbiddenWithoutChanges()
    {
        _quote.Status = QuoteStatus.InReview;

        var exception = await Assert.ThrowsAsync<ForbiddenException>(() => _handler.Handle(Command(QuoteStatus.Created), CancellationToken.None));

        Assert.Equal(ErrorCode.QuoteReviewerRequired, exception.Code);
        Assert.Equal(QuoteStatus.InReview, _quote.Status);
        await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Theory]
    [InlineData(QuoteStatus.Downloaded, QuoteStatus.Sent)]
    [InlineData(QuoteStatus.Sent, QuoteStatus.PendingPayment)]
    [InlineData(QuoteStatus.InReview, QuoteStatus.Cancelled)]
    public async Task Handle_SellerMovesAlongTheFlow_IsAllowed(QuoteStatus from, QuoteStatus to)
    {
        _quote.Status = from;

        await _handler.Handle(Command(to), CancellationToken.None);

        Assert.Equal(to, _quote.Status);
    }
}
