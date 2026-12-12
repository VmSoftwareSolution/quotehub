using QuoteHub.Application.Abstractions.Messaging;
using QuoteHub.Application.Common.Pagination;
using QuoteHub.Application.Common.Responses;
using QuoteHub.Application.Features.QuoteReasons.ListQuoteReasons.Dtos;

namespace QuoteHub.Application.Features.QuoteReasons.ListQuoteReasons.Queries;

public sealed record ListQuoteReasonsQuery(Guid TenantId, ListQuoteReasonsRequestDto Filter)
    : IRequest<ResultDto<PagedResultDto<QuoteReasonSummaryDto>>>;
