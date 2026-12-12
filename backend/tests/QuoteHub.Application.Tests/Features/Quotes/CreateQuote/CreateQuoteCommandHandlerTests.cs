using NSubstitute;
using QuoteHub.Application.Features.Quotes.CreateQuote.Commands;
using QuoteHub.Application.Interfaces;
using QuoteHub.Domain.Entities;
using QuoteHub.Domain.Enums;
using QuoteHub.Domain.Exceptions;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Tests.Features.Quotes.CreateQuote;

public class CreateQuoteCommandHandlerTests
{
    private readonly IQuoteRepository _quoteRepository = Substitute.For<IQuoteRepository>();
    private readonly IClientRepository _clientRepository = Substitute.For<IClientRepository>();
    private readonly IQuoteReasonRepository _quoteReasonRepository = Substitute.For<IQuoteReasonRepository>();
    private readonly ITenantBillingProfileRepository _billingProfileRepository = Substitute.For<ITenantBillingProfileRepository>();
    private readonly ITenantUserRepository _userRepository = Substitute.For<ITenantUserRepository>();
    private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();
    private readonly TimeProvider _timeProvider = Substitute.For<TimeProvider>();
    private readonly ClientEntity _client;
    private readonly QuoteReasonEntity _quoteReason;
    private readonly CreateQuoteCommandHandler _handler;

    public CreateQuoteCommandHandlerTests()
    {
        var template = QuoteEntities.Created();
        template.ClientId = CreateQuoteCommands.ClientId;
        template.QuoteReasonId = CreateQuoteCommands.QuoteReasonId;
        _client = QuoteEntities.Client(template);
        _quoteReason = QuoteEntities.Reason(template);

        _timeProvider.GetUtcNow().Returns(QuoteEntities.Now);
        _userRepository.FindActiveByIdentityAsync(QuoteEntities.TenantId, QuoteEntities.IdentityId, Arg.Any<CancellationToken>())
            .Returns(QuoteEntities.Seller());
        _billingProfileRepository.FindAsync(QuoteEntities.TenantId, Arg.Any<CancellationToken>()).Returns(QuoteEntities.Profile());
        _clientRepository.FindByIdAsync(QuoteEntities.TenantId, _client.Id, Arg.Any<CancellationToken>()).Returns(_client);
        _quoteReasonRepository.FindByIdAsync(QuoteEntities.TenantId, _quoteReason.Id, Arg.Any<CancellationToken>()).Returns(_quoteReason);
        _quoteRepository.NextNumberAsync(QuoteEntities.TenantId, Arg.Any<CancellationToken>()).Returns(12);

        _handler = new CreateQuoteCommandHandler(
            _quoteRepository, _clientRepository, _quoteReasonRepository, _billingProfileRepository, _userRepository, _unitOfWork, _timeProvider);
    }

    [Fact]
    public async Task Handle_ValidRequest_CreatesQuoteInCreatedStatusWithNextNumberAndHistory()
    {
        var key = Guid.NewGuid();

        var result = await _handler.Handle(CreateQuoteCommands.Command(key), CancellationToken.None);

        Assert.Equal(Message.QuoteCreated, result.Message);
        Assert.Equal(12, result.Results.Number);
        _quoteRepository.Received(1).Add(Arg.Is<QuoteEntity>(q =>
            q.Id == result.Results.QuoteId
            && q.TenantId == QuoteEntities.TenantId
            && q.Number == 12
            && q.Status == QuoteStatus.Created
            && q.Version == 1
            && q.IdempotencyKey == key
            && q.IssueCity == "Cali"
            && q.Description == "Mantenimiento de redes."
            && q.ContractReference == null
            && q.WithholdingOption == WithholdingOption.WithDeductions
            && q.Payments.Count == 0
            && q.StatusChanges.Count == 1
            && q.StatusChanges[0].FromStatus == null
            && q.StatusChanges[0].ToStatus == QuoteStatus.Created
            && q.StatusChanges[0].ChangedBy == "Laura Díaz"
            && q.CreatedAt == QuoteEntities.Now));
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_RepeatedIdempotencyKey_ReturnsTheExistingQuoteWithoutCreatingAnother()
    {
        var key = Guid.NewGuid();
        var existing = QuoteEntities.Created();
        _quoteRepository.FindByIdempotencyKeyAsync(QuoteEntities.TenantId, key, Arg.Any<CancellationToken>()).Returns(existing);

        var result = await _handler.Handle(CreateQuoteCommands.Command(key), CancellationToken.None);

        Assert.Equal(existing.Id, result.Results.QuoteId);
        Assert.Equal(existing.Number, result.Results.Number);
        _quoteRepository.DidNotReceive().Add(Arg.Any<QuoteEntity>());
        await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WithoutIdempotencyKey_DoesNotLookForPreviousRequests()
    {
        await _handler.Handle(CreateQuoteCommands.Command(), CancellationToken.None);

        await _quoteRepository.DidNotReceive().FindByIdempotencyKeyAsync(Arg.Any<Guid>(), Arg.Any<Guid>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_TenantWithoutBillingProfile_ThrowsConflict()
    {
        _billingProfileRepository.FindAsync(QuoteEntities.TenantId, Arg.Any<CancellationToken>()).Returns((TenantBillingProfileEntity?)null);

        var exception = await Assert.ThrowsAsync<ConflictException>(() => _handler.Handle(CreateQuoteCommands.Command(), CancellationToken.None));

        Assert.Equal(ErrorCode.QuoteBillingProfileMissing, exception.Code);
        _quoteRepository.DidNotReceive().Add(Arg.Any<QuoteEntity>());
    }

    [Fact]
    public async Task Handle_InactiveClient_ThrowsConflict()
    {
        _client.IsActive = false;

        var exception = await Assert.ThrowsAsync<ConflictException>(() => _handler.Handle(CreateQuoteCommands.Command(), CancellationToken.None));

        Assert.Equal(ErrorCode.ClientInactive, exception.Code);
    }

    [Fact]
    public async Task Handle_UnknownClient_ThrowsNotFound()
    {
        var command = CreateQuoteCommands.With(r => r with { ClientId = Guid.NewGuid() });

        var exception = await Assert.ThrowsAsync<NotFoundException>(() => _handler.Handle(command, CancellationToken.None));

        Assert.Equal(ErrorCode.ClientNotFound, exception.Code);
    }

    [Fact]
    public async Task Handle_InactiveQuoteReason_ThrowsConflict()
    {
        _quoteReason.IsActive = false;

        var exception = await Assert.ThrowsAsync<ConflictException>(() => _handler.Handle(CreateQuoteCommands.Command(), CancellationToken.None));

        Assert.Equal(ErrorCode.QuoteReasonInactive, exception.Code);
    }

    [Fact]
    public async Task Handle_UnknownQuoteReason_ThrowsNotFound()
    {
        var command = CreateQuoteCommands.With(r => r with { QuoteReasonId = Guid.NewGuid() });

        var exception = await Assert.ThrowsAsync<NotFoundException>(() => _handler.Handle(command, CancellationToken.None));

        Assert.Equal(ErrorCode.QuoteReasonNotFound, exception.Code);
    }
}
