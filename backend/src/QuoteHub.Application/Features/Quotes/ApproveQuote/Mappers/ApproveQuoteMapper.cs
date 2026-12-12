using QuoteHub.Application.Common.Responses;
using QuoteHub.Application.Features.Quotes.ApproveQuote.Dtos;
using QuoteHub.Domain.Entities;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Features.Quotes.ApproveQuote.Mappers;

public static class ApproveQuoteMapper
{
    public static ResultDto<ApproveQuoteResponseDto> ToResult(QuoteEntity quote) =>
        ResultDto<ApproveQuoteResponseDto>.Success(new ApproveQuoteResponseDto(quote.Id, quote.Status, quote.Version), Message.QuoteApproved);
}
