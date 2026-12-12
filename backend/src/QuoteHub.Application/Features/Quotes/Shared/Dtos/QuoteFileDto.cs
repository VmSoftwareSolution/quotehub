namespace QuoteHub.Application.Features.Quotes.Shared.Dtos;

public sealed record QuoteFileDto(string FileName, string ContentType, byte[] Content);
