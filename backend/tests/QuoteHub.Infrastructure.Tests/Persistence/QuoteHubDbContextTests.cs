using System.Security.Cryptography;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Options;
using Npgsql;
using QuoteHub.Domain.Exceptions;
using QuoteHub.Domain.Messages;
using QuoteHub.Infrastructure.Persistence;
using QuoteHub.Infrastructure.Security;

namespace QuoteHub.Infrastructure.Tests.Persistence;

public class QuoteHubDbContextTests
{
    [Fact]
    public async Task SaveChangesAsync_ConcurrencyConflict_ThrowsQuoteConcurrencyConflict()
    {
        await using var context = ContextFailingWith(new DbUpdateConcurrencyException("version changed"));

        var exception = await Assert.ThrowsAsync<ConflictException>(() => context.SaveChangesAsync());

        Assert.Equal(ErrorCode.QuoteConcurrencyConflict, exception.Code);
        Assert.Equal(Message.QuoteConcurrencyConflict, exception.Message);
    }

    [Fact]
    public async Task SaveChangesAsync_KnownUniqueViolation_ThrowsItsConflict()
    {
        var uniqueViolation = new PostgresException(
            "failure", "ERROR", "ERROR", PostgresErrorCodes.UniqueViolation, constraintName: UniqueConstraints.ClientTenantDocument);
        await using var context = ContextFailingWith(new DbUpdateException("save failed", uniqueViolation));

        var exception = await Assert.ThrowsAsync<ConflictException>(() => context.SaveChangesAsync());

        Assert.Equal(ErrorCode.ClientDocumentAlreadyRegistered, exception.Code);
    }

    [Fact]
    public async Task SaveChangesAsync_OtherDatabaseError_PropagatesIt()
    {
        await using var context = ContextFailingWith(new DbUpdateException("save failed"));

        await Assert.ThrowsAsync<DbUpdateException>(() => context.SaveChangesAsync());
    }

    private static QuoteHubDbContext ContextFailingWith(Exception failure)
    {
        var key = Convert.ToBase64String(RandomNumberGenerator.GetBytes(32));
        var protector = new SensitiveDataProtector(Options.Create(new EncryptionOptions
        {
            ActiveKeyId = "v1",
            Keys = new() { ["v1"] = key },
            LookupHashKey = key,
        }));
        var options = new DbContextOptionsBuilder<QuoteHubDbContext>()
            .UseNpgsql("Host=unused")
            .UseSnakeCaseNamingConvention()
            .AddInterceptors(new FailingSaveInterceptor(failure))
            .Options;

        return new QuoteHubDbContext(options, protector);
    }

    private sealed class FailingSaveInterceptor(Exception failure) : SaveChangesInterceptor
    {
        private readonly Exception _failure = failure;

        public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
            DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default) =>
            throw _failure;
    }
}
