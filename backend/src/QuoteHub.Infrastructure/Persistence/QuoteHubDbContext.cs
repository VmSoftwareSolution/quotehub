using Microsoft.EntityFrameworkCore;
using QuoteHub.Application.Interfaces;
using QuoteHub.Domain.Entities;
using QuoteHub.Domain.Exceptions;
using QuoteHub.Domain.Messages;
using QuoteHub.Infrastructure.Persistence.Configurations;
using QuoteHub.Infrastructure.Persistence.Converters;
using QuoteHub.Infrastructure.Security;

namespace QuoteHub.Infrastructure.Persistence;

public sealed class QuoteHubDbContext(DbContextOptions<QuoteHubDbContext> options, SensitiveDataProtector protector)
    : DbContext(options), IUnitOfWork
{
    private readonly SensitiveDataProtector _protector = protector;

    public DbSet<TenantEntity> Tenants => Set<TenantEntity>();

    public DbSet<TenantUserEntity> Users => Set<TenantUserEntity>();

    public DbSet<QuoteReasonEntity> QuoteReasons => Set<QuoteReasonEntity>();

    public DbSet<TenantBillingProfileEntity> BillingProfiles => Set<TenantBillingProfileEntity>();

    public DbSet<ClientEntity> Clients => Set<ClientEntity>();

    public DbSet<QuoteEntity> Quotes => Set<QuoteEntity>();

    public DbSet<QuoteDocumentEntity> QuoteDocuments => Set<QuoteDocumentEntity>();

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        StampTenantDocumentHashes();
        StampClientDocumentHashes();

        try
        {
            return await base.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex) when (UniqueViolationTranslator.Translate(ex) is { } conflict)
        {
            throw conflict;
        }
        catch (DbUpdateConcurrencyException)
        {
            throw new ConflictException(ErrorCode.QuoteConcurrencyConflict, Message.QuoteConcurrencyConflict);
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var encryptedString = new EncryptedStringConverter(_protector);

        modelBuilder.ApplyConfiguration(new TenantConfiguration(encryptedString));
        modelBuilder.ApplyConfiguration(new TenantRutConfiguration(encryptedString));
        modelBuilder.ApplyConfiguration(new TenantUserConfiguration(encryptedString));
        modelBuilder.ApplyConfiguration(new QuoteReasonConfiguration());
        modelBuilder.ApplyConfiguration(new TenantBillingProfileConfiguration(encryptedString));
        modelBuilder.ApplyConfiguration(new ClientConfiguration(encryptedString));
        modelBuilder.ApplyConfiguration(new QuoteConfiguration());
        modelBuilder.ApplyConfiguration(new QuotePaymentConfiguration());
        modelBuilder.ApplyConfiguration(new QuotePaymentAttachmentConfiguration());
        modelBuilder.ApplyConfiguration(new QuoteStatusChangeConfiguration());
        modelBuilder.ApplyConfiguration(new QuoteDocumentConfiguration());
    }

    private void StampTenantDocumentHashes()
    {
        var pending = ChangeTracker.Entries<TenantEntity>()
            .Where(e => e.State is EntityState.Added or EntityState.Modified);

        foreach (var entry in pending)
        {
            entry.Property<string>(TenantConfiguration.DocumentHashProperty).CurrentValue =
                _protector.ComputeLookupHash(entry.Entity.DocumentNumber);
        }
    }

    private void StampClientDocumentHashes()
    {
        var pending = ChangeTracker.Entries<ClientEntity>()
            .Where(e => e.State is EntityState.Added or EntityState.Modified);

        foreach (var entry in pending)
        {
            entry.Property<string>(ClientConfiguration.DocumentHashProperty).CurrentValue =
                _protector.ComputeLookupHash(entry.Entity.DocumentNumber);
        }
    }
}
