using NSubstitute;
using QuoteHub.Application.Features.QuoteReasons.ListQuoteReasons.Dtos;
using QuoteHub.Application.Features.QuoteReasons.ListQuoteReasons.Queries;
using QuoteHub.Application.Interfaces;
using QuoteHub.Domain.Entities;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Tests.Features.QuoteReasons.ListQuoteReasons;

public class ListQuoteReasonsQueryHandlerTests
{
    private readonly IQuoteReasonRepository _quoteReasonRepository = Substitute.For<IQuoteReasonRepository>();

    [Fact]
    public async Task Handle_ListsOnlyTheRequestedTenantWithItsFilters()
    {
        var quoteReason = QuoteReasonEntities.Repuestos();
        _quoteReasonRepository.ListAsync(Arg.Any<QuoteReasonListCriteria>(), Arg.Any<CancellationToken>())
            .Returns(new PagedEntities<QuoteReasonEntity>([quoteReason], 1));
        var handler = new ListQuoteReasonsQueryHandler(_quoteReasonRepository);

        var result = await handler.Handle(
            new ListQuoteReasonsQuery(QuoteReasonEntities.TenantId, new ListQuoteReasonsRequestDto { IsActive = true }), CancellationToken.None);

        Assert.Equal(Message.QuoteReasonsListed, result.Message);
        Assert.Equal(quoteReason.Id, Assert.Single(result.Results.Items).Id);
        await _quoteReasonRepository.Received(1).ListAsync(
            Arg.Is<QuoteReasonListCriteria>(c => c.TenantId == QuoteReasonEntities.TenantId && c.IsActive == true),
            Arg.Any<CancellationToken>());
    }
}
