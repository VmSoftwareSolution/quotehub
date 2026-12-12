using QuoteHub.Application.Abstractions.Messaging;
using QuoteHub.Application.Common.Responses;
using QuoteHub.Application.Features.Quotes.GetQuote.Dtos;

namespace QuoteHub.Application.Features.Quotes.GetQuote.Queries;

public sealed record GetQuoteQuery(Guid TenantId, Guid QuoteId, string IdentityId) : IRequest<ResultDto<QuoteDetailDto>>;
