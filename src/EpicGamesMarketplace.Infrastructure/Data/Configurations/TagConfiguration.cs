using EpicGamesMarketplace.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EpicGamesMarketplace.Infrastructure.Data.Configurations;

public class TagConfiguration : IEntityTypeConfiguration<Tag>
{
    public void Configure(EntityTypeBuilder<Tag> builder)
    {
        builder.HasKey(x => x.Id);
        
        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(100);
            
        builder.Property(x => x.Description)
            .HasMaxLength(500);
            
        // Unique constraint on Name
        builder.HasIndex(x => x.Name)
            .IsUnique();
            
        // Many-to-many relationship with AccountListing
        builder.HasMany(x => x.AccountListings)
            .WithMany(x => x.Tags)
            .UsingEntity("AccountListingTags");
    }
}