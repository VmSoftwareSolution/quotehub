using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuoteHub.Domain.Entities;

namespace QuoteHub.Infrastructure.Persistence.Configurations;

internal sealed class QuoteDocumentConfiguration : IEntityTypeConfiguration<QuoteDocumentEntity>
{
    public void Configure(EntityTypeBuilder<QuoteDocumentEntity> builder)
    {
        builder.ToTable("quote_documents");
        builder.HasKey(d => d.QuoteId);
        builder.Property(d => d.QuoteId).ValueGeneratedNever();

        builder.Property(d => d.FileName).HasMaxLength(100);
        builder.Property(d => d.StorageKey).HasMaxLength(300);
        builder.Property(d => d.ContentType).HasMaxLength(100);

        builder.HasOne<QuoteEntity>().WithOne().HasForeignKey<QuoteDocumentEntity>(d => d.QuoteId).OnDelete(DeleteBehavior.Cascade);
    }
}
