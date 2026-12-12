namespace QuoteHub.Domain.Exceptions;

public sealed class NotFoundException(string code, string message) : QuoteHubException(code, message);
