using Microsoft.AspNetCore.Http.HttpResults;
using QuoteHub.Application.Features.Quotes.Shared.Dtos;

namespace QuoteHub.Api.Extensions;

public static class FileResultExtensions
{
    public const string PdfContentType = "application/pdf";

    public static FileContentHttpResult ToFileResult(this QuoteFileDto file) => TypedResults.File(file.Content, file.ContentType, file.FileName);
}
