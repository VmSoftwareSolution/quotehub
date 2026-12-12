using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuoteHub.Domain.Entities;
using QuoteHub.Infrastructure.Persistence.Converters;

namespace QuoteHub.Infrastructure.Persistence.Configurations;

internal sealed class TenantRutConfiguration(EncryptedStringConverter encryptedString) : IEntityTypeConfiguration<TenantRutEntity>
{
    private readonly EncryptedStringConverter _encryptedString = encryptedString;

    public void Configure(EntityTypeBuilder<TenantRutEntity> builder)
    {
        builder.ToTable("tenant_ruts");
        builder.HasKey(r => r.Id);
        builder.Property(r => r.Id).ValueGeneratedNever();

        builder.Property(r => r.Rut).HasConversion(_encryptedString);
    }
}
