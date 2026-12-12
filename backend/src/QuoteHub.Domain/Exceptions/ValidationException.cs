using QuoteHub.Domain.Messages;
using Texts = QuoteHub.Domain.Messages.Message;

namespace QuoteHub.Domain.Exceptions;

public sealed class ValidationException(IDictionary<string, string[]> errors)
    : QuoteHubException(ErrorCode.ValidationFailed, Texts.ValidationFailed)
{
    public IDictionary<string, string[]> Errors { get; } = errors;
}
