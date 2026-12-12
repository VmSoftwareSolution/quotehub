using QuoteHub.Application.Common.Responses;
using QuoteHub.Application.Features.QuoteReasons.UpdateQuoteReason.Dtos;
using QuoteHub.Domain.Entities;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Features.QuoteReasons.UpdateQuoteReason.Mappers;

public static class UpdateQuoteReasonMapper
{
    public static void ApplyTo(this UpdateQuoteReasonRequestDto dto, QuoteReasonEntity quoteReason)
    {
        quoteReason.Name = dto.Name.Trim();
        quoteReason.Abbreviation = dto.Abbreviation.Trim().ToUpperInvariant();
        quoteReason.Description = dto.Description.Trim();
        quoteReason.IsActive = dto.IsActive;
    }

    public static ResultDto<UpdateQuoteReasonResponseDto> ToResult(QuoteReasonEntity quoteReason) =>
        ResultDto<UpdateQuoteReasonResponseDto>.Success(new UpdateQuoteReasonResponseDto(quoteReason.Id), Message.QuoteReasonUpdated);
}
