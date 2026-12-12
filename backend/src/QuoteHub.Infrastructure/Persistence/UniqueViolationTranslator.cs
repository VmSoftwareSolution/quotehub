using Microsoft.EntityFrameworkCore;
using Npgsql;
using QuoteHub.Domain.Exceptions;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Infrastructure.Persistence;

public static class UniqueViolationTranslator
{
    private static readonly Dictionary<string, (string Code, string Message)> _conflictByConstraint = new()
    {
        [UniqueConstraints.TenantDocument] = (ErrorCode.TenantDocumentAlreadyRegistered, Message.TenantDocumentAlreadyRegistered),
        [UniqueConstraints.UserTenantEmail] = (ErrorCode.UserAlreadyInTenant, Message.UserAlreadyInTenant),
        [UniqueConstraints.UserTenantIdentity] = (ErrorCode.UserAlreadyInTenant, Message.UserAlreadyInTenant),
        [UniqueConstraints.QuoteReasonTenantAbbreviation] =
            (ErrorCode.QuoteReasonAbbreviationAlreadyRegistered, Message.QuoteReasonAbbreviationAlreadyRegistered),
        [UniqueConstraints.QuoteReasonTenantName] = (ErrorCode.QuoteReasonNameAlreadyRegistered, Message.QuoteReasonNameAlreadyRegistered),
        [UniqueConstraints.ClientTenantDocument] = (ErrorCode.ClientDocumentAlreadyRegistered, Message.ClientDocumentAlreadyRegistered),
        [UniqueConstraints.QuoteTenantNumber] = (ErrorCode.QuoteNumberTaken, Message.QuoteNumberTaken),
        [UniqueConstraints.QuoteTenantIdempotencyKey] = (ErrorCode.QuoteRequestAlreadyProcessed, Message.QuoteRequestAlreadyProcessed),
        [UniqueConstraints.QuotePaymentIdempotencyKey] = (ErrorCode.QuoteRequestAlreadyProcessed, Message.QuoteRequestAlreadyProcessed),
    };

    public static ConflictException? Translate(DbUpdateException exception) =>
        exception.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation, ConstraintName: { } constraint }
            && _conflictByConstraint.TryGetValue(constraint, out var conflict)
            ? new ConflictException(conflict.Code, conflict.Message)
            : null;
}
