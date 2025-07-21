using EpicGamesMarketplace.Domain.Entities;
using EpicGamesMarketplace.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EpicGamesMarketplace.Infrastructure.Data.Configurations;

public class PurchaseConfiguration : IEntityTypeConfiguration<Purchase>
{
    public void Configure(EntityTypeBuilder<Purchase> builder)
    {
        builder.HasKey(x => x.Id);
        
        builder.Property(x => x.Amount)
            .HasPrecision(18, 2)
            .IsRequired();
            
        builder.Property(x => x.Status)
            .IsRequired()
            .HasConversion<string>()
            .HasDefaultValue(PurchaseStatus.Pending);
            
        builder.Property(x => x.CommissionAmount)
            .HasPrecision(18, 2);
            
        builder.Property(x => x.CommissionPaid)
            .HasDefaultValue(false);
            
        builder.Property(x => x.TransactionId)
            .HasMaxLength(100);
            
        builder.Property(x => x.PaymentMethod)
            .HasMaxLength(50);
            
        builder.Property(x => x.Notes)
            .HasMaxLength(1000);
            
        // Indexes for performance
        builder.HasIndex(x => x.Status);
        builder.HasIndex(x => x.CreatedAt);
        builder.HasIndex(x => x.CommissionPaid);
        
        // Relationship with Buyer (User)
        builder.HasOne(x => x.Buyer)
            .WithMany(x => x.Purchases)
            .HasForeignKey(x => x.BuyerId)
            .OnDelete(DeleteBehavior.Restrict);
            
        // Relationship with AccountListing
        builder.HasOne(x => x.AccountListing)
            .WithMany(x => x.Purchases)
            .HasForeignKey(x => x.AccountListingId)
            .OnDelete(DeleteBehavior.Restrict);
            
        // Relationship with ReferralSource
        builder.HasOne(x => x.ReferralSource)
            .WithMany(x => x.Purchases)
            .HasForeignKey(x => x.ReferralSourceId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.SetNull);
    }
}