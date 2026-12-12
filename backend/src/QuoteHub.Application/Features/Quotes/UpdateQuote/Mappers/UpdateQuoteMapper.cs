using QuoteHub.Application.Common.Responses;
using QuoteHub.Application.Features.Quotes.Shared.Mappers;
using QuoteHub.Application.Features.Quotes.UpdateQuote.Dtos;
using QuoteHub.Domain.Entities;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Features.Quotes.UpdateQuote.Mappers;

public static class UpdateQuoteMapper
{
    public static void ApplyTo(this UpdateQuoteRequestDto dto, QuoteEntity quote, DateTimeOffset now)
    {
        quote.ClientId = dto.ClientId;
        quote.QuoteReasonId = dto.QuoteReasonId;
        quote.IssueCity = dto.IssueCity.Trim();
        quote.IssueDate = dto.IssueDate;
        quote.Amount = dto.Amount;
        quote.Description = dto.Description.Trim();
        quote.PeriodStart = dto.PeriodStart;
        quote.PeriodEnd = dto.PeriodEnd;
        quote.ContractReference = QuoteChangeMapper.NullIfBlank(dto.ContractReference);
        quote.WithholdingOption = dto.WithholdingOption;
        quote.Touch(now);
    }

    public static ResultDto<UpdateQuoteResponseDto> ToResult(QuoteEntity quote) =>
        ResultDto<UpdateQuoteResponseDto>.Success(new UpdateQuoteResponseDto(quote.Id), Message.QuoteUpdated);
}
