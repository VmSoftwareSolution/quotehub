namespace QuoteHub.Application.Interfaces;

public interface IQuotePdfRenderer
{
    byte[] Render(QuotePdfContent content);

    IReadOnlyList<byte[]> RenderPages(QuotePdfContent content);
}
