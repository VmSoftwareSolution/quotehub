using NSubstitute;
using QuoteHub.Application.Features.QuoteReasons.GetQuoteReason.Queries;
using QuoteHub.Application.Interfaces;
using QuoteHub.Domain.Exceptions;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Tests.Features.QuoteReasons.GetQuoteReason;

public class GetQuoteReasonQueryHandlerTests
{
    private readonly IQuoteReasonRepository _quoteReasonRepository = Substitute.For<IQuoteReasonRepository>();
    private readonly GetQuoteReasonQueryHandler _handler;

    public GetQuoteReasonQueryHandlerTests()
    {
        _handler = new GetQuoteReasonQueryHandler(_quoteReasonRepository);
    }

    [Fact]
    public async Task Handle_ReasonOfTheTenant_ReturnsItsDetail()
    {
        var quoteReason = QuoteReasonEntities.Repuestos();
        _quoteReasonRepository.FindByIdAsync(quoteReason.TenantId, quoteReason.Id, Arg.Any<CancellationToken>()).Returns(quoteReason);

        var result = await _handler.Handle(new GetQuoteReasonQuery(quoteReason.TenantId, quoteReason.Id), CancellationToken.None);

        Assert.Equal(Message.QuoteReasonRetrieved, result.Message);
        Assert.Equal(quoteReason.Id, result.Results.Id);
        Assert.Equal("RE", result.Results.Abbreviation);
        Assert.Equal(quoteReason.Description, result.Results.Description);
    }

    [Fact]
    public async Task Handle_ReasonOfAnotherTenant_ThrowsNotFound()
    {
        var exception = await Assert.ThrowsAsync<NotFoundException>(() =>
            _handler.Handle(new GetQuoteReasonQuery(Guid.CreateVersion7(), Guid.CreateVersion7()), CancellationToken.None));

        Assert.Equal(ErrorCode.QuoteReasonNotFound, exception.Code);
    }
}
