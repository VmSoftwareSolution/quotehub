using NSubstitute;
using QuoteHub.Application.Features.QuoteReasons.CreateQuoteReason.Commands;
using QuoteHub.Application.Interfaces;
using QuoteHub.Domain.Entities;
using QuoteHub.Domain.Exceptions;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Tests.Features.QuoteReasons.CreateQuoteReason;

public class CreateQuoteReasonCommandHandlerTests
{
    private readonly IQuoteReasonRepository _quoteReasonRepository = Substitute.For<IQuoteReasonRepository>();
    private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();
    private readonly TimeProvider _timeProvider = Substitute.For<TimeProvider>();
    private readonly CreateQuoteReasonCommandHandler _handler;

    public CreateQuoteReasonCommandHandlerTests()
    {
        _timeProvider.GetUtcNow().Returns(QuoteReasonEntities.CreatedAt);
        _handler = new CreateQuoteReasonCommandHandler(_quoteReasonRepository, _unitOfWork, _timeProvider);
    }

    [Fact]
    public async Task Handle_AvailableNameAndAbbreviation_PersistsActiveReasonInTheTenant()
    {
        var result = await _handler.Handle(CreateQuoteReasonCommands.Soporte(), CancellationToken.None);

        Assert.Equal(Message.QuoteReasonCreated, result.Message);
        _quoteReasonRepository.Received(1).Add(Arg.Is<QuoteReasonEntity>(r =>
            r.Id == result.Results.QuoteReasonId
            && r.TenantId == QuoteReasonEntities.TenantId
            && r.Name == "Soporte técnico"
            && r.Abbreviation == "SO"
            && r.Description == "Visitas y horas de soporte técnico."
            && r.IsActive
            && r.CreatedAt == QuoteReasonEntities.CreatedAt));
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_NameAlreadyInTenant_ThrowsConflictWithoutSaving()
    {
        _quoteReasonRepository.IsNameTakenAsync(Arg.Any<QuoteReasonEntity>(), Arg.Any<CancellationToken>()).Returns(true);

        var exception = await Assert.ThrowsAsync<ConflictException>(() =>
            _handler.Handle(CreateQuoteReasonCommands.Soporte(), CancellationToken.None));

        Assert.Equal(ErrorCode.QuoteReasonNameAlreadyRegistered, exception.Code);
        _quoteReasonRepository.DidNotReceiveWithAnyArgs().Add(default!);
        await _unitOfWork.DidNotReceiveWithAnyArgs().SaveChangesAsync(default);
    }

    [Fact]
    public async Task Handle_AbbreviationAlreadyInTenant_ThrowsConflictWithoutSaving()
    {
        _quoteReasonRepository.IsAbbreviationTakenAsync(Arg.Is<QuoteReasonEntity>(r => r.Abbreviation == "SO"), Arg.Any<CancellationToken>())
            .Returns(true);

        var exception = await Assert.ThrowsAsync<ConflictException>(() =>
            _handler.Handle(CreateQuoteReasonCommands.Soporte(), CancellationToken.None));

        Assert.Equal(ErrorCode.QuoteReasonAbbreviationAlreadyRegistered, exception.Code);
        await _unitOfWork.DidNotReceiveWithAnyArgs().SaveChangesAsync(default);
    }
}
