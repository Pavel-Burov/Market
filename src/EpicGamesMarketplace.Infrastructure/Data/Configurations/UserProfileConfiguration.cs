using EpicGamesMarketplace.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EpicGamesMarketplace.Infrastructure.Data.Configurations;

public class UserProfileConfiguration : IEntityTypeConfiguration<UserProfile>
{
    public void Configure(EntityTypeBuilder<UserProfile> builder)
    {
        builder.HasKey(x => x.Id);
        
        builder.Property(x => x.UserId)
            .IsRequired();
            
        builder.Property(x => x.FirstName)
            .HasMaxLength(100);
            
        builder.Property(x => x.LastName)
            .HasMaxLength(100);
            
        builder.Property(x => x.DisplayName)
            .HasMaxLength(150);
            
        builder.Property(x => x.PhoneNumber)
            .HasMaxLength(20);
            
        builder.Property(x => x.Country)
            .HasMaxLength(100);
            
        builder.Property(x => x.City)
            .HasMaxLength(100);
            
        builder.Property(x => x.AvatarUrl)
            .HasMaxLength(500);
        
        // Relationships
        builder.HasOne(x => x.User)
            .WithOne(u => u.Profile)
            .HasForeignKey<UserProfile>(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);
            
        // Indexes
        builder.HasIndex(x => x.UserId)
            .IsUnique();
    }
}