using Microsoft.EntityFrameworkCore;
using Npgsql;
using QuoteHub.Domain.Messages;
using QuoteHub.Infrastructure.Persistence;

namespace QuoteHub.Infrastructure.Tests.Persistence;

public class UniqueViolationTranslatorTests
{
    [Theory]
    [InlineData(UniqueConstraints.TenantDocument, ErrorCode.TenantDocumentAlreadyRegistered)]
    [InlineData(UniqueConstraints.UserTenantEmail, ErrorCode.UserAlreadyInTenant)]
    [InlineData(UniqueConstraints.UserTenantIdentity, ErrorCode.UserAlreadyInTenant)]
    [InlineData(UniqueConstraints.QuoteReasonTenantAbbreviation, ErrorCode.QuoteReasonAbbreviationAlreadyRegistered)]
    [InlineData(UniqueConstraints.QuoteReasonTenantName, ErrorCode.QuoteReasonNameAlreadyRegistered)]
    [InlineData(UniqueConstraints.ClientTenantDocument, ErrorCode.ClientDocumentAlreadyRegistered)]
    public void Translate_KnownUniqueIndex_ReturnsConflictWithItsCode(string constraint, string expectedCode)
    {
        var conflict = UniqueViolationTranslator.Translate(UpdateFailure(PostgresErrorCodes.UniqueViolation, constraint));

        Assert.Equal(expectedCode, conflict?.Code);
    }

    [Fact]
    public void Translate_UnknownUniqueIndex_ReturnsNull()
    {
        Assert.Null(UniqueViolationTranslator.Translate(UpdateFailure(PostgresErrorCodes.UniqueViolation, "ux_something_else")));
    }

    [Fact]
    public void Translate_OtherDatabaseError_ReturnsNull()
    {
        Assert.Null(UniqueViolationTranslator.Translate(UpdateFailure(PostgresErrorCodes.ForeignKeyViolation, UniqueConstraints.TenantDocument)));
    }

    private static DbUpdateException UpdateFailure(string sqlState, string constraint) =>
        new("save failed", new PostgresException("failure", "ERROR", "ERROR", sqlState, constraintName: constraint));
}
