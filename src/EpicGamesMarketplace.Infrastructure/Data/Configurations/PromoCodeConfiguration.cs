using EpicGamesMarketplace.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EpicGamesMarketplace.Infrastructure.Data.Configurations;

public class PromoCodeConfiguration : IEntityTypeConfiguration<PromoCode>
{
    public void Configure(EntityTypeBuilder<PromoCode> builder)
    {
        builder.HasKey(x => x.Id);
        
        builder.Property(x => x.Code)
            .IsRequired()
            .HasMaxLength(50);
            
        builder.HasIndex(x => x.Code)
            .IsUnique();
            
        builder.Property(x => x.IsActive)
            .HasDefaultValue(true);
            
        builder.Property(x => x.UsageCount)
            .HasDefaultValue(0);
            
        builder.Property(x => x.TotalCommissionEarned)
            .HasPrecision(18, 2)
            .HasDefaultValue(0m);
            
        // Performance indexes
        builder.HasIndex(x => x.IsActive);
        builder.HasIndex(x => x.InfluencerId);
        builder.HasIndex(x => new { x.InfluencerId, x.IsActive });
        builder.HasIndex(x => x.ExpiresAt);
        
        // Relationship with Influencer (User)
        builder.HasOne(x => x.Influencer)
            .WithMany(x => x.PromoCodes)
            .HasForeignKey(x => x.InfluencerId)
            .OnDelete(DeleteBehavior.Cascade);
            
        // Relationship with AccountListings
        builder.HasMany(x => x.AccountListings)
            .WithOne(x => x.PromoCode)
            .HasForeignKey(x => x.PromoCodeId)
            .OnDelete(DeleteBehavior.SetNull);
            
        // Relationship with ReferralSources
        builder.HasMany(x => x.ReferralSources)
            .WithOne()
            .HasForeignKey("PromoCodeId")
            .OnDelete(DeleteBehavior.Cascade);
    }
}