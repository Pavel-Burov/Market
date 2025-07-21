using EpicGamesMarketplace.Domain.Entities;
using EpicGamesMarketplace.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EpicGamesMarketplace.Infrastructure.Data.Configurations;

public class ReferralSourceConfiguration : IEntityTypeConfiguration<ReferralSource>
{
    public void Configure(EntityTypeBuilder<ReferralSource> builder)
    {
        builder.HasKey(x => x.Id);
        
        builder.Property(x => x.Type)
            .IsRequired()
            .HasConversion<string>();
            
        builder.Property(x => x.SourceValue)
            .IsRequired()
            .HasMaxLength(255);
            
        builder.Property(x => x.IsActive)
            .HasDefaultValue(true);
            
        builder.Property(x => x.TotalClicks)
            .HasDefaultValue(0);
            
        builder.Property(x => x.TotalConversions)
            .HasDefaultValue(0);
            
        builder.Property(x => x.TotalCommissionEarned)
            .HasPrecision(18, 2)
            .HasDefaultValue(0m);
            
        // Indexes for performance
        builder.HasIndex(x => new { x.Type, x.SourceValue });
        builder.HasIndex(x => x.InfluencerId);
        
        // Relationship with Influencer (User)
        builder.HasOne(x => x.Influencer)
            .WithMany()
            .HasForeignKey(x => x.InfluencerId)
            .OnDelete(DeleteBehavior.Cascade);
            
        // Optional relationship with PromoCode
        builder.HasOne(x => x.PromoCode)
            .WithMany(x => x.ReferralSources)
            .HasForeignKey(x => x.PromoCodeId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Cascade);
            
        // Optional relationship with TrackedDomain
        builder.HasOne(x => x.TrackedDomain)
            .WithMany(x => x.ReferralSources)
            .HasForeignKey(x => x.TrackedDomainId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Cascade);
            
        // Relationship with Purchases
        builder.HasMany(x => x.Purchases)
            .WithOne(x => x.ReferralSource)
            .HasForeignKey(x => x.ReferralSourceId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}