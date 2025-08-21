using EpicGamesMarketplace.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Text.Json;

namespace EpicGamesMarketplace.Infrastructure.Data.Configurations;

public class AccountProcessingDataConfiguration : IEntityTypeConfiguration<AccountProcessingData>
{
    public void Configure(EntityTypeBuilder<AccountProcessingData> builder)
    {
        builder.ToTable("AccountProcessingData");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.PromoCode)
            .HasMaxLength(50);

        builder.Property(x => x.AccountDomain)
            .HasMaxLength(100);

        builder.Property(x => x.MarketStatus)
            .IsRequired()
            .HasMaxLength(50)
            .HasDefaultValue("pending");

        builder.Property(x => x.ItemId)
            .HasMaxLength(100);

        builder.Property(x => x.MarketItemId)
            .HasMaxLength(100);

        builder.Property(x => x.MarketUrl)
            .HasMaxLength(500);

        builder.Property(x => x.MarketError)
            .HasMaxLength(1000);

        builder.Property(x => x.AccountValue)
            .HasColumnType("decimal(18,2)");

        builder.Property(x => x.TotalValue)
            .HasColumnType("decimal(18,2)");

        // JSON columns for dictionaries
        builder.Property(x => x.Categories)
            .HasConversion(
                v => JsonSerializer.Serialize(v, (JsonSerializerOptions)null!),
                v => JsonSerializer.Deserialize<Dictionary<string, bool>>(v, (JsonSerializerOptions)null!) ?? new Dictionary<string, bool>())
            .HasColumnType("nvarchar(max)");

        builder.Property(x => x.CategoryValues)
            .HasConversion(
                v => JsonSerializer.Serialize(v, (JsonSerializerOptions)null!),
                v => JsonSerializer.Deserialize<Dictionary<string, decimal>>(v, (JsonSerializerOptions)null!) ?? new Dictionary<string, decimal>())
            .HasColumnType("nvarchar(max)");

        // Relationship with AccountListing (one-to-one)
        builder.HasOne(x => x.AccountListing)
            .WithOne(x => x.ProcessingData)
            .HasForeignKey<AccountProcessingData>(x => x.AccountListingId)
            .OnDelete(DeleteBehavior.Cascade);

        // Indexes
        builder.HasIndex(x => x.MarketStatus);
        builder.HasIndex(x => x.ProcessingStarted);
        builder.HasIndex(x => x.ProcessedAt);
        builder.HasIndex(x => x.Verified);
    }
}
