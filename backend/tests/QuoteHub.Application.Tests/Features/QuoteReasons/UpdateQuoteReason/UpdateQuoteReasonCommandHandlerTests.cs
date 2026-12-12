using NSubstitute;
using QuoteHub.Application.Features.QuoteReasons.UpdateQuoteReason.Commands;
using QuoteHub.Application.Features.QuoteReasons.UpdateQuoteReason.Dtos;
using QuoteHub.Application.Interfaces;
using QuoteHub.Domain.Entities;
using QuoteHub.Domain.Exceptions;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Tests.Features.QuoteReasons.UpdateQuoteReason;

public class UpdateQuoteReasonCommandHandlerTests
{
    private readonly IQuoteReasonRepository _quoteReasonRepository = Substitute.For<IQuoteReasonRepository>();
    private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();
    private readonly QuoteReasonEntity _quoteReason = QuoteReasonEntities.Repuestos();
    private readonly UpdateQuoteReasonCommandHandler _handler;

    public UpdateQuoteReasonCommandHandlerTests()
    {
        _quoteReasonRepository.FindByIdAsync(_quoteReason.TenantId, _quoteReason.Id, Arg.Any<CancellationToken>()).Returns(_quoteReason);
        _handler = new UpdateQuoteReasonCommandHandler(_quoteReasonRepository, _unitOfWork);
    }

    private UpdateQuoteReasonCommand Command(bool isActive = true) => new(_quoteReason.TenantId, _quoteReason.Id, new UpdateQuoteReasonRequestDto
    {
        Name = " Repuestos originales ",
        Abbreviation = "ro",
        Description = " Repuestos originales de fábrica. ",
        IsActive = isActive,
    });

    [Fact]
    public async Task Handle_ValidChanges_AppliesThemNormalizedAndSaves()
    {
        var result = await _handler.Handle(Command(), CancellationToken.None);

        Assert.Equal(Message.QuoteReasonUpdated, result.Message);
        Assert.Equal(_quoteReason.Id, result.Results.QuoteReasonId);
        Assert.Equal("Repuestos originales", _quoteReason.Name);
        Assert.Equal("RO", _quoteReason.Abbreviation);
        Assert.Equal("Repuestos originales de fábrica.", _quoteReason.Description);
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_InactiveReasonWithIsActiveTrue_ReactivatesIt()
    {
        _quoteReason.IsActive = false;

        await _handler.Handle(Command(isActive: true), CancellationToken.None);

        Assert.True(_quoteReason.IsActive);
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_ChecksUniquenessAgainstOtherReasonsOfTheSameEntity()
    {
        await _handler.Handle(Command(), CancellationToken.None);

        await _quoteReasonRepository.Received(1).IsNameTakenAsync(
            Arg.Is<QuoteReasonEntity>(r => r.Id == _quoteReason.Id && r.Name == "Repuestos originales"), Arg.Any<CancellationToken>());
        await _quoteReasonRepository.Received(1).IsAbbreviationTakenAsync(
            Arg.Is<QuoteReasonEntity>(r => r.Id == _quoteReason.Id && r.Abbreviation == "RO"), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_NameUsedByAnotherReason_ThrowsConflictWithoutSaving()
    {
        _quoteReasonRepository.IsNameTakenAsync(_quoteReason, Arg.Any<CancellationToken>()).Returns(true);

        var exception = await Assert.ThrowsAsync<ConflictException>(() => _handler.Handle(Command(), CancellationToken.None));

        Assert.Equal(ErrorCode.QuoteReasonNameAlreadyRegistered, exception.Code);
        await _unitOfWork.DidNotReceiveWithAnyArgs().SaveChangesAsync(default);
    }

    [Fact]
    public async Task Handle_AbbreviationUsedByAnotherReason_ThrowsConflictWithoutSaving()
    {
        _quoteReasonRepository.IsAbbreviationTakenAsync(_quoteReason, Arg.Any<CancellationToken>()).Returns(true);

        var exception = await Assert.ThrowsAsync<ConflictException>(() => _handler.Handle(Command(), CancellationToken.None));

        Assert.Equal(ErrorCode.QuoteReasonAbbreviationAlreadyRegistered, exception.Code);
        await _unitOfWork.DidNotReceiveWithAnyArgs().SaveChangesAsync(default);
    }

    [Fact]
    public async Task Handle_UnknownReason_ThrowsNotFound()
    {
        var exception = await Assert.ThrowsAsync<NotFoundException>(() =>
            _handler.Handle(Command() with { QuoteReasonId = Guid.CreateVersion7() }, CancellationToken.None));

        Assert.Equal(ErrorCode.QuoteReasonNotFound, exception.Code);
    }
}
