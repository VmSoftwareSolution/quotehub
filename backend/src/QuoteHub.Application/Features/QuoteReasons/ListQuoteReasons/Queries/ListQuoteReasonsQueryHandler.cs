using QuoteHub.Application.Abstractions.Messaging;
using QuoteHub.Application.Common.Pagination;
using QuoteHub.Application.Common.Responses;
using QuoteHub.Application.Features.QuoteReasons.ListQuoteReasons.Dtos;
using QuoteHub.Application.Features.QuoteReasons.ListQuoteReasons.Mappers;
using QuoteHub.Application.Interfaces;

namespace QuoteHub.Application.Features.QuoteReasons.ListQuoteReasons.Queries;

public sealed class ListQuoteReasonsQueryHandler(IQuoteReasonRepository quoteReasonRepository)
    : IRequestHandler<ListQuoteReasonsQuery, ResultDto<PagedResultDto<QuoteReasonSummaryDto>>>
{
    private readonly IQuoteReasonRepository _quoteReasonRepository = quoteReasonRepository;

    public async Task<ResultDto<PagedResultDto<QuoteReasonSummaryDto>>> Handle(ListQuoteReasonsQuery request, CancellationToken cancellationToken)
    {
        var criteria = request.Filter.ToCriteria(request.TenantId);

        var quoteReasons = await _quoteReasonRepository.ListAsync(criteria, cancellationToken);

        return quoteReasons.ToResult(criteria);
    }
}
