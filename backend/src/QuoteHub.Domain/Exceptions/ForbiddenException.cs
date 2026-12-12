namespace QuoteHub.Domain.Exceptions;

public sealed class ForbiddenException(string code, string message) : QuoteHubException(code, message);
