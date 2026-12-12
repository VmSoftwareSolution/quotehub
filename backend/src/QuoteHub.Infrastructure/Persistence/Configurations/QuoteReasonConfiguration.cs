using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuoteHub.Domain.Entities;

namespace QuoteHub.Infrastructure.Persistence.Configurations;

internal sealed class QuoteReasonConfiguration : IEntityTypeConfiguration<QuoteReasonEntity>
{
    public void Configure(EntityTypeBuilder<QuoteReasonEntity> builder)
    {
        builder.ToTable("quote_reasons");
        builder.HasKey(r => r.Id);
        builder.Property(r => r.Id).ValueGeneratedNever();

        builder.Property(r => r.Name).HasMaxLength(100);
        builder.Property(r => r.Abbreviation).HasMaxLength(2);
        builder.Property(r => r.Description).HasMaxLength(500);

        builder.HasOne<TenantEntity>()
            .WithMany()
            .HasForeignKey(r => r.TenantId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(r => new { r.TenantId, r.Abbreviation }).IsUnique().HasDatabaseName(UniqueConstraints.QuoteReasonTenantAbbreviation);
    }
}
