using Microsoft.EntityFrameworkCore;
using QuoteHub.Application.Interfaces;
using QuoteHub.Domain.Entities;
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

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        StampTenantDocumentHashes();

        try
        {
            return await base.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex) when (UniqueViolationTranslator.Translate(ex) is { } conflict)
        {
            throw conflict;
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var encryptedString = new EncryptedStringConverter(_protector);

        modelBuilder.ApplyConfiguration(new TenantConfiguration(encryptedString));
        modelBuilder.ApplyConfiguration(new TenantRutConfiguration(encryptedString));
        modelBuilder.ApplyConfiguration(new TenantUserConfiguration(encryptedString));
        modelBuilder.ApplyConfiguration(new QuoteReasonConfiguration());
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
}
