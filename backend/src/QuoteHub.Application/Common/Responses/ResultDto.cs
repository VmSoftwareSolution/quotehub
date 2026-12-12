namespace QuoteHub.Application.Common.Responses;

public sealed record ResultDto<T>(string Message, T Results)
{
    public static ResultDto<T> Success(T results, string message) => new(message, results);
}
