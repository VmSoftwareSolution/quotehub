using NSubstitute;
using QuoteHub.Application.Features.QuoteReasons.DeleteQuoteReason.Commands;
using QuoteHub.Application.Interfaces;
using QuoteHub.Domain.Entities;
using QuoteHub.Domain.Exceptions;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Tests.Features.QuoteReasons.DeleteQuoteReason;

public class DeleteQuoteReasonCommandHandlerTests
{
    private readonly IQuoteReasonRepository _quoteReasonRepository = Substitute.For<IQuoteReasonRepository>();
    private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();
    private readonly QuoteReasonEntity _quoteReason = QuoteReasonEntities.Repuestos();
    private readonly DeleteQuoteReasonCommandHandler _handler;

    public DeleteQuoteReasonCommandHandlerTests()
    {
        _quoteReasonRepository.FindByIdAsync(_quoteReason.TenantId, _quoteReason.Id, Arg.Any<CancellationToken>()).Returns(_quoteReason);
        _handler = new DeleteQuoteReasonCommandHandler(_quoteReasonRepository, _unitOfWork);
    }

    private DeleteQuoteReasonCommand Command() => new(_quoteReason.TenantId, _quoteReason.Id);

    [Fact]
    public async Task Handle_ActiveReason_MarksItInactiveKeepingItsData()
    {
        var result = await _handler.Handle(Command(), CancellationToken.None);

        Assert.Equal(Message.QuoteReasonDeleted, result.Message);
        Assert.Equal(_quoteReason.Id, result.Results.QuoteReasonId);
        Assert.False(_quoteReason.IsActive);
        Assert.Equal("RE", _quoteReason.Abbreviation);
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_AlreadyInactiveReason_ThrowsConflict()
    {
        _quoteReason.IsActive = false;

        var exception = await Assert.ThrowsAsync<ConflictException>(() => _handler.Handle(Command(), CancellationToken.None));

        Assert.Equal(ErrorCode.QuoteReasonAlreadyInactive, exception.Code);
        await _unitOfWork.DidNotReceiveWithAnyArgs().SaveChangesAsync(default);
    }

    [Fact]
    public async Task Handle_ReasonOfAnotherTenant_ThrowsNotFound()
    {
        var exception = await Assert.ThrowsAsync<NotFoundException>(() =>
            _handler.Handle(Command() with { TenantId = Guid.CreateVersion7() }, CancellationToken.None));

        Assert.Equal(ErrorCode.QuoteReasonNotFound, exception.Code);
    }
}
