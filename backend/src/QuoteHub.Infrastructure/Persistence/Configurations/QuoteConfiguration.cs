using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuoteHub.Domain.Entities;
using QuoteHub.Domain.Enums;
using QuoteHub.Infrastructure.Persistence.Converters;

namespace QuoteHub.Infrastructure.Persistence.Configurations;

internal sealed class QuoteConfiguration : IEntityTypeConfiguration<QuoteEntity>
{
    public const int AmountPrecision = 14;

    public const int AmountScale = 2;

    public void Configure(EntityTypeBuilder<QuoteEntity> builder)
    {
        builder.ToTable("quotes");
        builder.HasKey(q => q.Id);
        builder.Property(q => q.Id).ValueGeneratedNever();

        builder.Property(q => q.IssueCity).HasMaxLength(100);
        builder.Property(q => q.Amount).HasPrecision(AmountPrecision, AmountScale);
        builder.Property(q => q.Description).HasMaxLength(2000);
        builder.Property(q => q.ContractReference).HasMaxLength(50);
        builder.Property(q => q.WithholdingOption).HasConversion(new SnakeCaseEnumConverter<WithholdingOption>()).HasMaxLength(30);
        builder.Property(q => q.Status).HasConversion(new SnakeCaseEnumConverter<QuoteStatus>()).HasMaxLength(20);
        builder.Property(q => q.Version).IsConcurrencyToken();

        builder.HasOne<TenantEntity>().WithMany().HasForeignKey(q => q.TenantId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<ClientEntity>().WithMany().HasForeignKey(q => q.ClientId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<QuoteReasonEntity>().WithMany().HasForeignKey(q => q.QuoteReasonId).OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(q => q.Payments).WithOne().HasForeignKey(p => p.QuoteId).OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(q => q.StatusChanges).WithOne().HasForeignKey(c => c.QuoteId).OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(q => new { q.TenantId, q.Number }).IsUnique().HasDatabaseName(UniqueConstraints.QuoteTenantNumber);
        builder.HasIndex(q => new { q.TenantId, q.IdempotencyKey }).IsUnique().HasDatabaseName(UniqueConstraints.QuoteTenantIdempotencyKey);
        builder.HasIndex(q => q.ClientId);
    }
}
