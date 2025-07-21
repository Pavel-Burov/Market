using EpicGamesMarketplace.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EpicGamesMarketplace.Infrastructure.Data.Configurations;

public class TrackedDomainConfiguration : IEntityTypeConfiguration<TrackedDomain>
{
    public void Configure(EntityTypeBuilder<TrackedDomain> builder)
    {
        builder.HasKey(x => x.Id);
        
        builder.Property(x => x.Domain)
            .IsRequired()
            .HasMaxLength(255);
            
        builder.HasIndex(x => x.Domain);
        
        builder.Property(x => x.IsActive)
            .HasDefaultValue(true);
            
        builder.Property(x => x.ClickCount)
            .HasDefaultValue(0);
            
        builder.Property(x => x.ConversionCount)
            .HasDefaultValue(0);
            
        // Unique constraint on Domain + InfluencerId
        builder.HasIndex(x => new { x.Domain, x.InfluencerId })
            .IsUnique();
            
        // Relationship with Influencer (User)
        builder.HasOne(x => x.Influencer)
            .WithMany(x => x.TrackedDomains)
            .HasForeignKey(x => x.InfluencerId)
            .OnDelete(DeleteBehavior.Cascade);
            
        // Relationship with ReferralSources
        builder.HasMany(x => x.ReferralSources)
            .WithOne()
            .HasForeignKey("TrackedDomainId")
            .OnDelete(DeleteBehavior.Cascade);
    }
}