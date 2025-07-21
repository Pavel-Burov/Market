using EpicGamesMarketplace.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EpicGamesMarketplace.Infrastructure.Data.Configurations;

public class TransactionConfiguration : IEntityTypeConfiguration<Transaction>
{
    public void Configure(EntityTypeBuilder<Transaction> builder)
    {
        builder.HasKey(x => x.Id);
        
        builder.Property(x => x.UserId)
            .IsRequired();
            
        builder.Property(x => x.Amount)
            .HasPrecision(18, 2)
            .IsRequired();
            
        builder.Property(x => x.Type)
            .IsRequired();
            
        builder.Property(x => x.Status)
            .IsRequired();
            
        builder.Property(x => x.Description)
            .HasMaxLength(500)
            .IsRequired();
            
        builder.Property(x => x.Reference)
            .HasMaxLength(100);
            
        builder.Property(x => x.BalanceBefore)
            .HasPrecision(18, 2)
            .IsRequired();
            
        builder.Property(x => x.BalanceAfter)
            .HasPrecision(18, 2)
            .IsRequired();
            
        builder.Property(x => x.PaymentMethod)
            .HasMaxLength(50);
            
        builder.Property(x => x.PaymentReference)
            .HasMaxLength(200);
        
        // Relationships
        builder.HasOne(x => x.User)
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);
            
        builder.HasOne(x => x.Purchase)
            .WithMany()
            .HasForeignKey(x => x.PurchaseId)
            .OnDelete(DeleteBehavior.SetNull)
            .IsRequired(false);
            
        // Indexes
        builder.HasIndex(x => x.UserId);
        builder.HasIndex(x => x.Type);
        builder.HasIndex(x => x.Status);
        builder.HasIndex(x => x.CreatedAt);
        builder.HasIndex(x => new { x.UserId, x.CreatedAt });
    }
}