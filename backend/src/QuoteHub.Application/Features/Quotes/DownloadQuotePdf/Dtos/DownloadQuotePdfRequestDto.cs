namespace QuoteHub.Application.Features.Quotes.DownloadQuotePdf.Dtos;

public sealed record DownloadQuotePdfRequestDto
{
    public required int Version { get; init; }
}
