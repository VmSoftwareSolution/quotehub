using NSubstitute;
using QuoteHub.Application.Features.Quotes.PreviewQuote.Queries;
using QuoteHub.Application.Interfaces;
using QuoteHub.Domain.Entities;
using QuoteHub.Domain.Enums;
using QuoteHub.Domain.Exceptions;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Tests.Features.Quotes.PreviewQuote;

public class PreviewQuoteQueryHandlerTests
{
    private readonly IQuoteRepository _quoteRepository = Substitute.For<IQuoteRepository>();
    private readonly ITenantRepository _tenantRepository = Substitute.For<ITenantRepository>();
    private readonly ITenantBillingProfileRepository _billingProfileRepository = Substitute.For<ITenantBillingProfileRepository>();
    private readonly IClientRepository _clientRepository = Substitute.For<IClientRepository>();
    private readonly IQuotePdfRenderer _pdfRenderer = Substitute.For<IQuotePdfRenderer>();
    private readonly QuoteEntity _quote = QuoteEntities.Created();
    private readonly PreviewQuoteQueryHandler _handler;

    public PreviewQuoteQueryHandlerTests()
    {
        _quoteRepository.FindByIdAsync(QuoteEntities.TenantId, _quote.Id, Arg.Any<CancellationToken>()).Returns(_quote);
        _tenantRepository.FindByIdAsync(QuoteEntities.TenantId, Arg.Any<CancellationToken>()).Returns(QuoteEntities.Tenant());
        _billingProfileRepository.FindAsync(QuoteEntities.TenantId, Arg.Any<CancellationToken>()).Returns(QuoteEntities.Profile());
        _clientRepository.FindByIdAsync(QuoteEntities.TenantId, _quote.ClientId, Arg.Any<CancellationToken>()).Returns(QuoteEntities.Client(_quote));
        _pdfRenderer.RenderPages(Arg.Any<QuotePdfContent>()).Returns([[1, 2], [3, 4]]);
        _handler = new PreviewQuoteQueryHandler(_quoteRepository, _tenantRepository, _billingProfileRepository, _clientRepository, _pdfRenderer);
    }

    [Fact]
    public async Task Handle_CreatedQuote_ReturnsDraftPagesAsImages()
    {
        var result = await _handler.Handle(new PreviewQuoteQuery(QuoteEntities.TenantId, _quote.Id), CancellationToken.None);

        Assert.Equal(Message.QuotePreviewGenerated, result.Message);
        Assert.Equal("image/png", result.Results.ContentType);
        Assert.Equal(2, result.Results.Pages.Count);
        _pdfRenderer.Received(1).RenderPages(Arg.Is<QuotePdfContent>(content => content.IsDraft));
        _pdfRenderer.DidNotReceive().Render(Arg.Any<QuotePdfContent>());
    }

    [Theory]
    [InlineData(QuoteStatus.Approved)]
    [InlineData(QuoteStatus.Downloaded)]
    [InlineData(QuoteStatus.Paid)]
    [InlineData(QuoteStatus.Cancelled)]
    public async Task Handle_QuoteOutOfDraft_ThrowsPreviewNotAllowed(QuoteStatus status)
    {
        _quote.Status = status;

        var exception = await Assert.ThrowsAsync<ConflictException>(
            () => _handler.Handle(new PreviewQuoteQuery(QuoteEntities.TenantId, _quote.Id), CancellationToken.None));

        Assert.Equal(ErrorCode.QuotePreviewNotAllowed, exception.Code);
    }
}
