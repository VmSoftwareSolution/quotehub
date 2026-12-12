namespace QuoteHub.Domain.Exceptions;

public abstract class QuoteHubException(string code, string message) : Exception(message)
{
    public string Code { get; } = code;
}
