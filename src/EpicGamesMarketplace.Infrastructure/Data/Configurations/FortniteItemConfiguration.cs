using EpicGamesMarketplace.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EpicGamesMarketplace.Infrastructure.Data.Configurations;

public class FortniteItemConfiguration : IEntityTypeConfiguration<FortniteItem>
{
    public void Configure(EntityTypeBuilder<FortniteItem> builder)
    {
        builder.HasKey(x => x.Id);
        
        builder.Property(x => x.ItemId)
            .IsRequired()
            .HasMaxLength(100);
            
        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(200);
            
        builder.Property(x => x.Rarity)
            .IsRequired()
            .HasMaxLength(50);
            
        builder.Property(x => x.Type)
            .IsRequired()
            .HasMaxLength(50);
            
        builder.Property(x => x.IconUrl)
            .HasMaxLength(500);
            
        builder.Property(x => x.Description)
            .HasMaxLength(1000);
            
        builder.Property(x => x.Value)
            .HasPrecision(18, 2);
            
        // Performance indexes for faster lookups
        builder.HasIndex(x => x.ItemId);
        builder.HasIndex(x => new { x.Type, x.Rarity });
        builder.HasIndex(x => x.FortniteAccountDataId);
        builder.HasIndex(x => x.Type);
        builder.HasIndex(x => x.Rarity);
        
        // Relationship with FortniteAccountData
        builder.HasOne(x => x.FortniteAccountData)
            .WithMany(x => x.Items)
            .HasForeignKey(x => x.FortniteAccountDataId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}