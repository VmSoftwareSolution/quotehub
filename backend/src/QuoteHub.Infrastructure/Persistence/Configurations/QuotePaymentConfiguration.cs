using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuoteHub.Domain.Entities;

namespace QuoteHub.Infrastructure.Persistence.Configurations;

internal sealed class QuotePaymentConfiguration : IEntityTypeConfiguration<QuotePaymentEntity>
{
    public void Configure(EntityTypeBuilder<QuotePaymentEntity> builder)
    {
        builder.ToTable("quote_payments");
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id).ValueGeneratedNever();

        builder.Property(p => p.Amount).HasPrecision(QuoteConfiguration.AmountPrecision, QuoteConfiguration.AmountScale);
        builder.Property(p => p.Note).HasMaxLength(500);
        builder.Property(p => p.RegisteredBy).HasMaxLength(150);


        builder.HasOne<TenantUserEntity>().WithMany().HasForeignKey(p => p.RegisteredByUserId).OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(p => p.Attachments).WithOne().HasForeignKey(a => a.PaymentId).OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(p => new { p.QuoteId, p.IdempotencyKey }).IsUnique().HasDatabaseName(UniqueConstraints.QuotePaymentIdempotencyKey);
    }
}
