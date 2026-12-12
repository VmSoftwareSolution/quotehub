namespace QuoteHub.Domain.Exceptions;

public sealed class ConflictException(string code, string message) : QuoteHubException(code, message);
