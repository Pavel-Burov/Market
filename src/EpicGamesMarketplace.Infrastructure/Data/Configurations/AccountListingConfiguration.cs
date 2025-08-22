using EpicGamesMarketplace.Domain.Entities;
using EpicGamesMarketplace.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EpicGamesMarketplace.Infrastructure.Data.Configurations;

public class AccountListingConfiguration : IEntityTypeConfiguration<AccountListing>
{
    public void Configure(EntityTypeBuilder<AccountListing> builder)
    {
        builder.HasKey(x => x.Id);
        
        builder.Property(x => x.Title)
            .IsRequired()
            .HasMaxLength(200);
            
        builder.Property(x => x.Description)
            .HasMaxLength(2000);
            
        builder.Property(x => x.Price)
            .HasPrecision(18, 2)
            .IsRequired();
            
        builder.Property(x => x.Category)
            .IsRequired()
            .HasConversion<string>();
            
        builder.Property(x => x.Status)
            .IsRequired()
            .HasConversion<string>()
            .HasDefaultValue(AccountStatus.Pending);
            
        builder.Property(x => x.IsNegotiable)
            .HasDefaultValue(false);
            
        builder.Property(x => x.IsFeatured)
            .HasDefaultValue(false);
            
        // Consolidated credential fields
        builder.Property(x => x.AccountEmail)
            .HasMaxLength(255);
            
        builder.Property(x => x.AccountPassword)
            .HasMaxLength(255);
            
        builder.Property(x => x.EmailPassword)
            .HasMaxLength(255);
            
        builder.Property(x => x.AccountId)
            .HasMaxLength(100);
        
        // Consolidated processing fields
        builder.Property(x => x.TotalValue)
            .HasPrecision(18, 2)
            .HasDefaultValue(0m);
            
        builder.Property(x => x.ProcessingStatus)
            .HasMaxLength(50)
            .HasDefaultValue("pending");
            
        builder.Property(x => x.IsVerified)
            .HasDefaultValue(false);
            
        // Performance indexes
        builder.HasIndex(x => x.Category);
        builder.HasIndex(x => x.Status);
        builder.HasIndex(x => x.Price);
        builder.HasIndex(x => x.IsFeatured);
        builder.HasIndex(x => x.CreatedAt);
        builder.HasIndex(x => new { x.Category, x.Status, x.Price });
        builder.HasIndex(x => x.ProcessingStatus);
        builder.HasIndex(x => x.IsVerified);
        
        // Simple text search using LIKE - we can implement full-text search later
        // For now, we'll use regular indexes on Title and Description for basic search
            
        // Relationships
        builder.HasOne(x => x.Seller)
            .WithMany(x => x.AccountListings)
            .HasForeignKey(x => x.SellerId)
            .OnDelete(DeleteBehavior.Restrict);
            

            
        // One-to-one relationships with account data
        builder.HasOne(x => x.EpicData)
            .WithOne(x => x.AccountListing)
            .HasForeignKey<EpicAccountData>(x => x.AccountListingId)
            .OnDelete(DeleteBehavior.Cascade);
            
        builder.HasOne(x => x.FortniteData)
            .WithOne(x => x.AccountListing)
            .HasForeignKey<FortniteAccountData>(x => x.AccountListingId)
            .OnDelete(DeleteBehavior.Cascade);
            
        // One-to-many relationships
        builder.HasMany(x => x.Screenshots)
            .WithOne(x => x.AccountListing)
            .HasForeignKey(x => x.AccountListingId)
            .OnDelete(DeleteBehavior.Cascade);
            
        // Many-to-many relationship with Tags is configured in TagConfiguration
            
        builder.HasMany(x => x.Purchases)
            .WithOne(x => x.AccountListing)
            .HasForeignKey(x => x.AccountListingId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}