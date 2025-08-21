using EpicGamesMarketplace.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Text.Json;

namespace EpicGamesMarketplace.Infrastructure.Data.Configurations;

public class AccountMetadataConfiguration : IEntityTypeConfiguration<AccountMetadata>
{
    public void Configure(EntityTypeBuilder<AccountMetadata> builder)
    {
        builder.ToTable("AccountMetadata");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.ProcessingTime)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(x => x.CheckerVersion)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(x => x.ApiVersion)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(x => x.Timestamp)
            .IsRequired();

        builder.Property(x => x.SuccessRate)
            .HasDefaultValue(0);

        // JSON column for data completeness dictionary
        builder.Property(x => x.DataCompleteness)
            .HasConversion(
                v => JsonSerializer.Serialize(v, (JsonSerializerOptions)null!),
                v => JsonSerializer.Deserialize<Dictionary<string, bool>>(v, (JsonSerializerOptions)null!) ?? new Dictionary<string, bool>())
            .HasColumnType("nvarchar(max)");

        // Relationship with AccountListing (one-to-one)
        builder.HasOne(x => x.AccountListing)
            .WithOne(x => x.Metadata)
            .HasForeignKey<AccountMetadata>(x => x.AccountListingId)
            .OnDelete(DeleteBehavior.Cascade);

        // Indexes
        builder.HasIndex(x => x.CheckerVersion);
        builder.HasIndex(x => x.ApiVersion);
        builder.HasIndex(x => x.Timestamp);
    }
}
