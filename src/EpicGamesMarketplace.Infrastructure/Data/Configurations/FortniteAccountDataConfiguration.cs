using EpicGamesMarketplace.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Text.Json;

namespace EpicGamesMarketplace.Infrastructure.Data.Configurations;

public class FortniteAccountDataConfiguration : IEntityTypeConfiguration<FortniteAccountData>
{
    public void Configure(EntityTypeBuilder<FortniteAccountData> builder)
    {
        builder.HasKey(x => x.Id);
        
        builder.Property(x => x.FortniteValue)
            .HasPrecision(18, 2)
            .HasDefaultValue(0m);
            
        builder.Property(x => x.TotalItems)
            .HasDefaultValue(0);
            
        builder.Property(x => x.OutfitCount)
            .HasDefaultValue(0);
            
        builder.Property(x => x.BackpackCount)
            .HasDefaultValue(0);
            
        builder.Property(x => x.PickaxeCount)
            .HasDefaultValue(0);
            
        builder.Property(x => x.GliderCount)
            .HasDefaultValue(0);
            
        builder.Property(x => x.WrapCount)
            .HasDefaultValue(0);
            
        builder.Property(x => x.EmoteCount)
            .HasDefaultValue(0);
            
        // JSON serialization for TypeCounts dictionary with proper options
        var jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = false
        };
        
        builder.Property(x => x.TypeCounts)
            .HasConversion(
                v => JsonSerializer.Serialize(v, jsonOptions),
                v => JsonSerializer.Deserialize<Dictionary<string, int>>(v, jsonOptions) ?? new Dictionary<string, int>())
            .HasColumnType("jsonb")
            .HasDefaultValueSql("'{}'::jsonb");
            
        // Relationship with AccountListing
        builder.HasOne(x => x.AccountListing)
            .WithOne(x => x.FortniteData)
            .HasForeignKey<FortniteAccountData>(x => x.AccountListingId)
            .OnDelete(DeleteBehavior.Cascade);
            
        // Relationship with FortniteItems
        builder.HasMany(x => x.Items)
            .WithOne(x => x.FortniteAccountData)
            .HasForeignKey(x => x.FortniteAccountDataId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}