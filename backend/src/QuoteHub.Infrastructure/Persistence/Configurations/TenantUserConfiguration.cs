using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuoteHub.Domain.Entities;
using QuoteHub.Domain.Enums;
using QuoteHub.Infrastructure.Persistence.Converters;

namespace QuoteHub.Infrastructure.Persistence.Configurations;

internal sealed class TenantUserConfiguration(EncryptedStringConverter encryptedString) : IEntityTypeConfiguration<TenantUserEntity>
{
    private readonly EncryptedStringConverter _encryptedString = encryptedString;

    public void Configure(EntityTypeBuilder<TenantUserEntity> builder)
    {
        builder.ToTable("users");
        builder.HasKey(u => u.Id);
        builder.Property(u => u.Id).ValueGeneratedNever();

        builder.Property(u => u.IdentityId).HasColumnName("keycloak_user_id").HasMaxLength(36);
        builder.Property(u => u.DocumentNumber).HasConversion(_encryptedString);
        builder.Property(u => u.FullName).HasMaxLength(150);
        builder.Property(u => u.Email).HasMaxLength(254);
        builder.Property(u => u.Role)
            .HasConversion(v => v.ToString().ToLowerInvariant(), v => Enum.Parse<UserRole>(v, true))
            .HasMaxLength(20);

        builder.HasOne<TenantEntity>()
            .WithMany()
            .HasForeignKey(u => u.TenantId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(u => new { u.TenantId, u.Email }).IsUnique().HasDatabaseName(UniqueConstraints.UserTenantEmail);
        builder.HasIndex(u => new { u.TenantId, u.IdentityId }).IsUnique().HasDatabaseName(UniqueConstraints.UserTenantIdentity);
        builder.HasIndex(u => u.IdentityId);
    }
}
