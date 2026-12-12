using QuoteHub.Application.Common.Responses;
using QuoteHub.Application.Features.QuoteReasons.GetQuoteReason.Dtos;
using QuoteHub.Domain.Entities;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Features.QuoteReasons.GetQuoteReason.Mappers;

public static class GetQuoteReasonMapper
{
    public static ResultDto<QuoteReasonDetailDto> ToResult(this QuoteReasonEntity quoteReason) =>
        ResultDto<QuoteReasonDetailDto>.Success(ToQuoteReasonDetail(quoteReason), Message.QuoteReasonRetrieved);

    private static QuoteReasonDetailDto ToQuoteReasonDetail(QuoteReasonEntity quoteReason) => new()
    {
        Id = quoteReason.Id,
        TenantId = quoteReason.TenantId,
        Name = quoteReason.Name,
        Abbreviation = quoteReason.Abbreviation,
        Description = quoteReason.Description,
        IsActive = quoteReason.IsActive,
        CreatedAt = quoteReason.CreatedAt,
    };
}
