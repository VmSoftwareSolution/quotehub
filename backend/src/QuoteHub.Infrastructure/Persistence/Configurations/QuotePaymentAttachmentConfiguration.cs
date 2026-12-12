using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuoteHub.Domain.Entities;

namespace QuoteHub.Infrastructure.Persistence.Configurations;

internal sealed class QuotePaymentAttachmentConfiguration : IEntityTypeConfiguration<QuotePaymentAttachmentEntity>
{
    public void Configure(EntityTypeBuilder<QuotePaymentAttachmentEntity> builder)
    {
        builder.ToTable("quote_payment_attachments");
        builder.HasKey(a => a.Id);
        builder.Property(a => a.Id).ValueGeneratedNever();

        builder.Property(a => a.FileName).HasMaxLength(150);
        builder.Property(a => a.StorageKey).HasMaxLength(300);
        builder.Property(a => a.ContentType).HasMaxLength(100);

        builder.HasIndex(a => a.PaymentId);
    }
}
