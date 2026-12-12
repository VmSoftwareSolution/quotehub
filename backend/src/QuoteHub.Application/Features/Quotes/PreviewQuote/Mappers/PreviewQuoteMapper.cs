using QuoteHub.Application.Common.Responses;
using QuoteHub.Application.Features.Quotes.PreviewQuote.Dtos;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Features.Quotes.PreviewQuote.Mappers;

public static class PreviewQuoteMapper
{
    private const string _pageContentType = "image/png";

    public static ResultDto<QuotePreviewDto> ToResult(IReadOnlyList<byte[]> pages) =>
        ResultDto<QuotePreviewDto>.Success(new QuotePreviewDto { ContentType = _pageContentType, Pages = pages }, Message.QuotePreviewGenerated);
}
