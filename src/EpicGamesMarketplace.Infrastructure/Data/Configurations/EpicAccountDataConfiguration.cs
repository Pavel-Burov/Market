using EpicGamesMarketplace.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Text.Json;

namespace EpicGamesMarketplace.Infrastructure.Data.Configurations;

public class EpicAccountDataConfiguration : IEntityTypeConfiguration<EpicAccountData>
{
    public void Configure(EntityTypeBuilder<EpicAccountData> builder)
    {
        builder.HasKey(x => x.Id);
        
        builder.Property(x => x.AccountId)
            .IsRequired()
            .HasMaxLength(100);
            
        builder.Property(x => x.Email)
            .IsRequired()
            .HasMaxLength(255);
            
        builder.Property(x => x.Password)
            .IsRequired()
            .HasMaxLength(255);
            
        builder.Property(x => x.EmailPassword)
            .HasMaxLength(255);
            
        builder.Property(x => x.TotalValue)
            .HasPrecision(18, 2)
            .HasDefaultValue(0m);
            
        builder.Property(x => x.TotalGames)
            .HasDefaultValue(0);
            
        // JSON serialization for Games list with proper options
        var jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = false
        };
        
        builder.Property(x => x.Games)
            .HasConversion(
                v => JsonSerializer.Serialize(v, jsonOptions),
                v => JsonSerializer.Deserialize<List<string>>(v, jsonOptions) ?? new List<string>())
            .HasColumnType("jsonb")
            .HasDefaultValueSql("'[]'::jsonb");
            
        // JSON serialization for EpicGamesTitles list
        builder.Property(x => x.EpicGamesTitles)
            .HasConversion(
                v => JsonSerializer.Serialize(v, jsonOptions),
                v => JsonSerializer.Deserialize<List<string>>(v, jsonOptions) ?? new List<string>())
            .HasColumnType("jsonb")
            .HasDefaultValueSql("'[]'::jsonb");
            
        builder.Property(x => x.TotalCostRub)
            .HasPrecision(18, 2)
            .HasDefaultValue(0m);
            
        builder.Property(x => x.TotalCostUsd)
            .HasPrecision(18, 2)
            .HasDefaultValue(0m);
            
        builder.Property(x => x.FormattedTotalRub)
            .HasMaxLength(50)
            .HasDefaultValue(string.Empty);
            
        builder.Property(x => x.FormattedTotalUsd)
            .HasMaxLength(50)
            .HasDefaultValue(string.Empty);
            
        // Relationship with AccountListing
        builder.HasOne(x => x.AccountListing)
            .WithOne(x => x.EpicData)
            .HasForeignKey<EpicAccountData>(x => x.AccountListingId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}