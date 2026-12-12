using QuoteHub.Application.Abstractions.Messaging;
using QuoteHub.Application.Common.Responses;
using QuoteHub.Application.Features.Quotes.PreviewQuote.Dtos;

namespace QuoteHub.Application.Features.Quotes.PreviewQuote.Queries;

public sealed record PreviewQuoteQuery(Guid TenantId, Guid QuoteId) : IRequest<ResultDto<QuotePreviewDto>>;
