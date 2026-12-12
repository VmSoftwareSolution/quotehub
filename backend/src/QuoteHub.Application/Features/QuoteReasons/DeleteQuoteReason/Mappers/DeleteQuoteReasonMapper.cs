using QuoteHub.Application.Common.Responses;
using QuoteHub.Application.Features.QuoteReasons.DeleteQuoteReason.Dtos;
using QuoteHub.Domain.Entities;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Features.QuoteReasons.DeleteQuoteReason.Mappers;

public static class DeleteQuoteReasonMapper
{
    public static void MarkInactive(this QuoteReasonEntity quoteReason) => quoteReason.IsActive = false;

    public static ResultDto<DeleteQuoteReasonResponseDto> ToResult(QuoteReasonEntity quoteReason) =>
        ResultDto<DeleteQuoteReasonResponseDto>.Success(new DeleteQuoteReasonResponseDto(quoteReason.Id), Message.QuoteReasonDeleted);
}
