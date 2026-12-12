using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuoteHub.Domain.Entities;
using QuoteHub.Domain.Enums;
using QuoteHub.Infrastructure.Persistence.Converters;

namespace QuoteHub.Infrastructure.Persistence.Configurations;

internal sealed class TenantBillingProfileConfiguration(EncryptedStringConverter encryptedString) : IEntityTypeConfiguration<TenantBillingProfileEntity>
{
    private readonly EncryptedStringConverter _encryptedString = encryptedString;

    public void Configure(EntityTypeBuilder<TenantBillingProfileEntity> builder)
    {
        builder.ToTable("tenant_billing_profiles");
        builder.HasKey(p => p.TenantId);
        builder.Property(p => p.TenantId).ValueGeneratedNever();

        builder.Property(p => p.DocumentIssuePlace).HasMaxLength(100);
        builder.Property(p => p.EconomicActivities).HasMaxLength(100);
        builder.Property(p => p.TaxRegime).HasMaxLength(200);
        builder.Property(p => p.Address).HasMaxLength(200);
        builder.Property(p => p.City).HasMaxLength(100);
        builder.Property(p => p.Phone).HasMaxLength(30);
        builder.Property(p => p.Email).HasMaxLength(254);
        builder.Property(p => p.BankName).HasMaxLength(100);
        builder.Property(p => p.BankAccountType).HasConversion(new SnakeCaseEnumConverter<BankAccountType>()).HasMaxLength(20);
        builder.Property(p => p.BankAccountNumber).HasConversion(_encryptedString);
        builder.Property(p => p.Declarations).HasMaxLength(4000);

        builder.HasOne<TenantEntity>()
            .WithOne()
            .HasForeignKey<TenantBillingProfileEntity>(p => p.TenantId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
