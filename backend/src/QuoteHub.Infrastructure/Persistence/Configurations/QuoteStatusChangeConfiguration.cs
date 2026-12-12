using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuoteHub.Domain.Entities;
using QuoteHub.Domain.Enums;
using QuoteHub.Infrastructure.Persistence.Converters;

namespace QuoteHub.Infrastructure.Persistence.Configurations;

internal sealed class QuoteStatusChangeConfiguration : IEntityTypeConfiguration<QuoteStatusChangeEntity>
{
    public void Configure(EntityTypeBuilder<QuoteStatusChangeEntity> builder)
    {
        builder.ToTable("quote_status_changes");
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).ValueGeneratedNever();

        builder.Property(c => c.FromStatus).HasConversion(new SnakeCaseEnumConverter<QuoteStatus>()).HasMaxLength(20);
        builder.Property(c => c.ToStatus).HasConversion(new SnakeCaseEnumConverter<QuoteStatus>()).HasMaxLength(20);
        builder.Property(c => c.Note).HasMaxLength(500);
        builder.Property(c => c.ChangedBy).HasMaxLength(150);

        builder.HasOne<TenantUserEntity>().WithMany().HasForeignKey(c => c.ChangedByUserId).OnDelete(DeleteBehavior.Restrict);
    }
}
