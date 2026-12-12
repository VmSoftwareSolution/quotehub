using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuoteHub.Domain.Entities;
using QuoteHub.Infrastructure.Persistence.Converters;

namespace QuoteHub.Infrastructure.Persistence.Configurations;

internal sealed class ClientConfiguration(EncryptedStringConverter encryptedString) : IEntityTypeConfiguration<ClientEntity>
{
    public const string DocumentHashProperty = "DocumentHash";

    private const int _lookupHashLength = 64;

    private readonly EncryptedStringConverter _encryptedString = encryptedString;

    public void Configure(EntityTypeBuilder<ClientEntity> builder)
    {
        builder.ToTable("clients");
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).ValueGeneratedNever();

        builder.Property(c => c.Name).HasMaxLength(200);
        builder.Property(c => c.DocumentType).HasConversion<string>().HasMaxLength(5);
        builder.Property(c => c.DocumentNumber).HasConversion(_encryptedString);
        builder.Property<string>(DocumentHashProperty).IsRequired().HasMaxLength(_lookupHashLength).IsFixedLength();
        builder.Property(c => c.Address).HasMaxLength(200);
        builder.Property(c => c.City).HasMaxLength(100);
        builder.Property(c => c.ContactName).HasMaxLength(150);
        builder.Property(c => c.ContactEmail).HasMaxLength(254);
        builder.Property(c => c.ContactPhone).HasMaxLength(30);

        builder.HasOne<TenantEntity>()
            .WithMany()
            .HasForeignKey(c => c.TenantId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(nameof(ClientEntity.TenantId), nameof(ClientEntity.DocumentType), DocumentHashProperty)
            .IsUnique()
            .HasDatabaseName(UniqueConstraints.ClientTenantDocument);
    }
}
