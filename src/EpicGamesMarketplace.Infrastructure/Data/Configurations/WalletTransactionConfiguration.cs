using EpicGamesMarketplace.Domain.Entities;
using EpicGamesMarketplace.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EpicGamesMarketplace.Infrastructure.Data.Configurations;

public class WalletTransactionConfiguration : IEntityTypeConfiguration<WalletTransaction>
{
    public void Configure(EntityTypeBuilder<WalletTransaction> builder)
    {
        builder.HasKey(x => x.Id);
        
        // Amount configuration
        builder.Property(x => x.Amount)
            .HasPrecision(18, 2)
            .IsRequired();
            
        builder.Property(x => x.BalanceBefore)
            .HasPrecision(18, 2)
            .IsRequired();
            
        builder.Property(x => x.BalanceAfter)
            .HasPrecision(18, 2)
            .IsRequired();
        
        // String properties
        builder.Property(x => x.Description)
            .HasMaxLength(500)
            .IsRequired();
            
        builder.Property(x => x.Reference)
            .HasMaxLength(100);
            
        builder.Property(x => x.PaymentMethod)
            .HasMaxLength(50);
            
        builder.Property(x => x.PaymentReference)
            .HasMaxLength(255);
        
        // Enums
        builder.Property(x => x.Type)
            .HasConversion<string>()
            .HasMaxLength(50)
            .IsRequired();
            
        builder.Property(x => x.Status)
            .HasConversion<string>()
            .HasMaxLength(50)
            .IsRequired()
            .HasDefaultValue(TransactionStatus.Pending);
        
        // Relationships
        builder.HasOne(x => x.User)
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);
            
        builder.HasOne(x => x.Purchase)
            .WithMany()
            .HasForeignKey(x => x.PurchaseId)
            .OnDelete(DeleteBehavior.SetNull);
        
        // Performance indexes
        builder.HasIndex(x => new { x.UserId, x.Type })
            .HasDatabaseName("IX_WalletTransactions_UserId_Type");
            
        builder.HasIndex(x => x.Status)
            .HasDatabaseName("IX_WalletTransactions_Status");
            
        builder.HasIndex(x => x.CreatedAt)
            .HasDatabaseName("IX_WalletTransactions_CreatedAt");
            
        builder.HasIndex(x => x.PurchaseId)
            .HasDatabaseName("IX_WalletTransactions_PurchaseId");
            
        builder.HasIndex(x => x.ProcessedAt)
            .HasDatabaseName("IX_WalletTransactions_ProcessedAt");
    }
}

