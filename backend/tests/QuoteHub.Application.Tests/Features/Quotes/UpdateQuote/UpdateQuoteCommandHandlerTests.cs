using NSubstitute;
using QuoteHub.Application.Features.Quotes.UpdateQuote.Commands;
using QuoteHub.Application.Features.Quotes.UpdateQuote.Dtos;
using QuoteHub.Application.Interfaces;
using QuoteHub.Domain.Entities;
using QuoteHub.Domain.Enums;
using QuoteHub.Domain.Exceptions;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Tests.Features.Quotes.UpdateQuote;

public class UpdateQuoteCommandHandlerTests
{
    private readonly IQuoteRepository _quoteRepository = Substitute.For<IQuoteRepository>();
    private readonly IClientRepository _clientRepository = Substitute.For<IClientRepository>();
    private readonly IQuoteReasonRepository _quoteReasonRepository = Substitute.For<IQuoteReasonRepository>();
    private readonly ITenantRepository _tenantRepository = Substitute.For<ITenantRepository>();
    private readonly ITenantUserRepository _userRepository = Substitute.For<ITenantUserRepository>();
    private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();
    private readonly TimeProvider _timeProvider = Substitute.For<TimeProvider>();
    private readonly QuoteEntity _quote = QuoteEntities.In(QuoteStatus.InReview);
    private readonly ClientEntity _client;
    private readonly QuoteReasonEntity _quoteReason;
    private readonly UpdateQuoteCommandHandler _handler;

    public UpdateQuoteCommandHandlerTests()
    {
        _client = QuoteEntities.Client(_quote);
        _quoteReason = QuoteEntities.Reason(_quote);
        _timeProvider.GetUtcNow().Returns(QuoteEntities.Now);
        _quoteRepository.FindByIdAsync(QuoteEntities.TenantId, _quote.Id, Arg.Any<CancellationToken>()).Returns(_quote);
        _clientRepository.FindByIdAsync(QuoteEntities.TenantId, _client.Id, Arg.Any<CancellationToken>()).Returns(_client);
        _quoteReasonRepository.FindByIdAsync(QuoteEntities.TenantId, _quoteReason.Id, Arg.Any<CancellationToken>()).Returns(_quoteReason);
        _tenantRepository.FindByIdAsync(QuoteEntities.TenantId, Arg.Any<CancellationToken>()).Returns(QuoteEntities.Tenant(requireApprovalForPdf: true));
        ActingAs(UserRole.Supervisor);
        _handler = new UpdateQuoteCommandHandler(
            _quoteRepository, _clientRepository, _quoteReasonRepository, _tenantRepository, _userRepository, _unitOfWork, _timeProvider);
    }

    private void ActingAs(UserRole role) =>
        _userRepository.FindActiveByIdentityAsync(QuoteEntities.TenantId, QuoteEntities.IdentityId, Arg.Any<CancellationToken>())
            .Returns(QuoteEntities.Seller(role));

    private UpdateQuoteCommand Command(int? version = null, Guid? clientId = null) => new(QuoteEntities.TenantId, _quote.Id, QuoteEntities.IdentityId, new UpdateQuoteRequestDto
    {
        ClientId = clientId ?? _client.Id,
        QuoteReasonId = _quoteReason.Id,
        IssueCity = " Bogotá ",
        IssueDate = new DateOnly(2026, 12, 10),
        Amount = 2_000_000m,
        Description = " Nuevo concepto ",
        ContractReference = " OS-1 ",
        Version = version ?? _quote.Version,
    });

    [Fact]
    public async Task Handle_CurrentVersionInReview_AppliesChangesAndIncrementsVersion()
    {
        var result = await _handler.Handle(Command(), CancellationToken.None);

        Assert.Equal(Message.QuoteUpdated, result.Message);
        Assert.Equal("Bogotá", _quote.IssueCity);
        Assert.Equal(2_000_000m, _quote.Amount);
        Assert.Equal("Nuevo concepto", _quote.Description);
        Assert.Equal("OS-1", _quote.ContractReference);
        Assert.Null(_quote.PeriodStart);
        Assert.Equal(5, _quote.Version);
        Assert.Equal(QuoteEntities.Now, _quote.UpdatedAt);
        Assert.Equal(QuoteStatus.InReview, _quote.Status);
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_StaleVersion_ThrowsConcurrencyConflictWithoutChanges()
    {
        var exception = await Assert.ThrowsAsync<ConflictException>(() => _handler.Handle(Command(version: 3), CancellationToken.None));

        Assert.Equal(ErrorCode.QuoteConcurrencyConflict, exception.Code);
        Assert.Equal("Cali", _quote.IssueCity);
        await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Theory]
    [InlineData(QuoteStatus.Approved)]
    [InlineData(QuoteStatus.Downloaded)]
    [InlineData(QuoteStatus.Sent)]
    [InlineData(QuoteStatus.Paid)]
    [InlineData(QuoteStatus.Cancelled)]
    public async Task Handle_FrozenOrFinalQuote_ThrowsNotEditable(QuoteStatus status)
    {
        _quote.Status = status;

        var exception = await Assert.ThrowsAsync<ConflictException>(() => _handler.Handle(Command(), CancellationToken.None));

        Assert.Equal(ErrorCode.QuoteNotEditable, exception.Code);
    }

    [Fact]
    public async Task Handle_UnknownQuote_ThrowsNotFound()
    {
        var command = Command() with { QuoteId = Guid.NewGuid() };

        var exception = await Assert.ThrowsAsync<NotFoundException>(() => _handler.Handle(command, CancellationToken.None));

        Assert.Equal(ErrorCode.QuoteNotFound, exception.Code);
    }

    [Fact]
    public async Task Handle_KeepsItsClientEvenIfItWasDeactivated()
    {
        _client.IsActive = false;

        await _handler.Handle(Command(), CancellationToken.None);

        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_SwitchToAnInactiveClient_ThrowsConflict()
    {
        var other = QuoteEntities.Client(_quote, isActive: false);
        other.Id = Guid.NewGuid();
        _clientRepository.FindByIdAsync(QuoteEntities.TenantId, other.Id, Arg.Any<CancellationToken>()).Returns(other);

        var exception = await Assert.ThrowsAsync<ConflictException>(() => _handler.Handle(Command(clientId: other.Id), CancellationToken.None));

        Assert.Equal(ErrorCode.ClientInactive, exception.Code);
    }

    [Fact]
    public async Task Handle_SellerOnQuoteInReview_ThrowsForbiddenWithoutChanges()
    {
        ActingAs(UserRole.Vendedor);

        var exception = await Assert.ThrowsAsync<ForbiddenException>(() => _handler.Handle(Command(), CancellationToken.None));

        Assert.Equal(ErrorCode.QuoteReviewerRequired, exception.Code);
        Assert.Equal("Cali", _quote.IssueCity);
        await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_SellerOnCreatedQuote_AppliesChanges()
    {
        ActingAs(UserRole.Vendedor);
        _quote.Status = QuoteStatus.Created;

        await _handler.Handle(Command(), CancellationToken.None);

        Assert.Equal("Bogotá", _quote.IssueCity);
    }

    [Fact]
    public async Task Handle_SellerInReviewWhenTenantDoesNotRequireApproval_AppliesChanges()
    {
        ActingAs(UserRole.Vendedor);
        _tenantRepository.FindByIdAsync(QuoteEntities.TenantId, Arg.Any<CancellationToken>()).Returns(QuoteEntities.Tenant(requireApprovalForPdf: false));

        await _handler.Handle(Command(), CancellationToken.None);

        Assert.Equal("Bogotá", _quote.IssueCity);
    }
}
