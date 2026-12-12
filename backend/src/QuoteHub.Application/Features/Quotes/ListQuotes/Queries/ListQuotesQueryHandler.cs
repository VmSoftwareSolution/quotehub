using QuoteHub.Application.Abstractions.Messaging;
using QuoteHub.Application.Common.Pagination;
using QuoteHub.Application.Common.Responses;
using QuoteHub.Application.Features.Quotes.ListQuotes.Dtos;
using QuoteHub.Application.Features.Quotes.ListQuotes.Mappers;
using QuoteHub.Application.Interfaces;

namespace QuoteHub.Application.Features.Quotes.ListQuotes.Queries;

public sealed class ListQuotesQueryHandler(IQuoteRepository quoteRepository)
    : IRequestHandler<ListQuotesQuery, ResultDto<PagedResultDto<QuoteSummaryDto>>>
{
    private readonly IQuoteRepository _quoteRepository = quoteRepository;

    public async Task<ResultDto<PagedResultDto<QuoteSummaryDto>>> Handle(ListQuotesQuery request, CancellationToken cancellationToken)
    {
        var criteria = request.Filter.ToCriteria(request.TenantId);

        var quotes = await _quoteRepository.ListAsync(criteria, cancellationToken);

        return quotes.ToResult(criteria);
    }
}
