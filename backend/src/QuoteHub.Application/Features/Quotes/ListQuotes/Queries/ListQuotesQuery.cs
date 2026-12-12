using QuoteHub.Application.Abstractions.Messaging;
using QuoteHub.Application.Common.Pagination;
using QuoteHub.Application.Common.Responses;
using QuoteHub.Application.Features.Quotes.ListQuotes.Dtos;

namespace QuoteHub.Application.Features.Quotes.ListQuotes.Queries;

public sealed record ListQuotesQuery(Guid TenantId, ListQuotesRequestDto Filter) : IRequest<ResultDto<PagedResultDto<QuoteSummaryDto>>>;
