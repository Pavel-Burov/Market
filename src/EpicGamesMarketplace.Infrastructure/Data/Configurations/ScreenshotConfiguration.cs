using EpicGamesMarketplace.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EpicGamesMarketplace.Infrastructure.Data.Configurations;

public class ScreenshotConfiguration : IEntityTypeConfiguration<Screenshot>
{
    public void Configure(EntityTypeBuilder<Screenshot> builder)
    {
        builder.HasKey(x => x.Id);
        
        builder.Property(x => x.Url)
            .IsRequired()
            .HasMaxLength(500);
            
        builder.Property(x => x.Description)
            .HasMaxLength(500);
            
        builder.Property(x => x.Order)
            .HasDefaultValue(0);
            
        // Index for ordering
        builder.HasIndex(x => new { x.AccountListingId, x.Order });
        
        // Relationship with AccountListing
        builder.HasOne(x => x.AccountListing)
            .WithMany(x => x.Screenshots)
            .HasForeignKey(x => x.AccountListingId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}