using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuoteHub.Domain.Entities;
using QuoteHub.Domain.Enums;
using QuoteHub.Infrastructure.Persistence.Converters;

namespace QuoteHub.Infrastructure.Persistence.Configurations;

internal sealed class TenantConfiguration(EncryptedStringConverter encryptedString) : IEntityTypeConfiguration<TenantEntity>
{
    public const string DocumentHashProperty = "DocumentHash";

    private const int LookupHashLength = 64;

    private readonly EncryptedStringConverter _encryptedString = encryptedString;

    public void Configure(EntityTypeBuilder<TenantEntity> builder)
    {
        builder.ToTable("tenants");
        builder.HasKey(t => t.Id);
        builder.Property(t => t.Id).ValueGeneratedNever();

        builder.Property(t => t.PersonType)
            .HasConversion(v => v.ToString().ToLowerInvariant(), v => Enum.Parse<PersonType>(v, true))
            .HasMaxLength(10);
        builder.Property(t => t.DisplayName).HasMaxLength(150);
        builder.Property(t => t.LegalName).HasMaxLength(200);
        builder.Property(t => t.DocumentType).HasConversion<string>().HasMaxLength(5);
        builder.Property(t => t.DocumentNumber).HasConversion(_encryptedString);
        builder.Property<string>(DocumentHashProperty).IsRequired().HasMaxLength(LookupHashLength).IsFixedLength();

        builder.HasMany(t => t.Ruts)
            .WithOne()
            .HasForeignKey(r => r.TenantId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(nameof(TenantEntity.DocumentType), DocumentHashProperty)
            .IsUnique()
            .HasDatabaseName(UniqueConstraints.TenantDocument);
    }
}
