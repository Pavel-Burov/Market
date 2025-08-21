using EpicGamesMarketplace.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EpicGamesMarketplace.Infrastructure.Data.Configurations;

public class AccountAnalyticsConfiguration : IEntityTypeConfiguration<AccountAnalytics>
{
    public void Configure(EntityTypeBuilder<AccountAnalytics> builder)
    {
        builder.ToTable("AccountAnalytics");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.EstimatedDemand)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(x => x.PriceCompetitiveness)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(x => x.RecommendedCategory)
            .IsRequired();

        builder.Property(x => x.SimilarListingsCount)
            .HasDefaultValue(0);

        builder.Property(x => x.AverageMarketPrice)
            .HasColumnType("decimal(18,2)");

        builder.Property(x => x.PriceRangeMin)
            .HasColumnType("decimal(18,2)");

        builder.Property(x => x.PriceRangeMax)
            .HasColumnType("decimal(18,2)");

        // Relationship with AccountListing (one-to-one)
        builder.HasOne(x => x.AccountListing)
            .WithOne(x => x.Analytics)
            .HasForeignKey<AccountAnalytics>(x => x.AccountListingId)
            .OnDelete(DeleteBehavior.Cascade);

        // Indexes
        builder.HasIndex(x => x.EstimatedDemand);
        builder.HasIndex(x => x.PriceCompetitiveness);
        builder.HasIndex(x => x.RecommendedCategory);
        builder.HasIndex(x => x.AverageMarketPrice);
    }
}
