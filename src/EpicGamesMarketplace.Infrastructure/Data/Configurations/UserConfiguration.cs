using EpicGamesMarketplace.Domain.Entities;
using EpicGamesMarketplace.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EpicGamesMarketplace.Infrastructure.Data.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.HasKey(x => x.Id);
        
        builder.Property(x => x.Email)
            .IsRequired()
            .HasMaxLength(255);
            
        builder.HasIndex(x => x.Email)
            .IsUnique();
            
        builder.Property(x => x.PasswordHash)
            .IsRequired()
            .HasMaxLength(255);
            
        builder.Property(x => x.Role)
            .IsRequired()
            .HasConversion<string>();
            
        builder.Property(x => x.Balance)
            .HasPrecision(18, 2)
            .HasDefaultValue(0m);
            
        builder.Property(x => x.IsInfluencer)
            .HasDefaultValue(false);
            
        builder.Property(x => x.CommissionRate)
            .HasPrecision(5, 4)
            .HasDefaultValue(0m);
            
        // Performance indexes
        builder.HasIndex(x => x.Role);
        builder.HasIndex(x => x.IsInfluencer);
        builder.HasIndex(x => new { x.Role, x.IsInfluencer });
        
        // Navigation properties
        builder.HasMany(x => x.PromoCodes)
            .WithOne(x => x.Influencer)
            .HasForeignKey(x => x.InfluencerId)
            .OnDelete(DeleteBehavior.Cascade);
            
        builder.HasMany(x => x.TrackedDomains)
            .WithOne(x => x.Influencer)
            .HasForeignKey(x => x.InfluencerId)
            .OnDelete(DeleteBehavior.Cascade);
            
        builder.HasMany(x => x.AccountListings)
            .WithOne(x => x.Seller)
            .HasForeignKey(x => x.SellerId)
            .OnDelete(DeleteBehavior.Restrict);
            
        builder.HasMany(x => x.Purchases)
            .WithOne(x => x.Buyer)
            .HasForeignKey(x => x.BuyerId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}