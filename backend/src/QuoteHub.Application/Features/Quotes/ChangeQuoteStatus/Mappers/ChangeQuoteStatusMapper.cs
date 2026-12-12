using QuoteHub.Application.Common.Responses;
using QuoteHub.Application.Features.Quotes.ChangeQuoteStatus.Dtos;
using QuoteHub.Domain.Entities;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Features.Quotes.ChangeQuoteStatus.Mappers;

public static class ChangeQuoteStatusMapper
{
    public static ResultDto<ChangeQuoteStatusResponseDto> ToResult(QuoteEntity quote) =>
        ResultDto<ChangeQuoteStatusResponseDto>.Success(new ChangeQuoteStatusResponseDto(quote.Id, quote.Status), Message.QuoteStatusChanged);
}
