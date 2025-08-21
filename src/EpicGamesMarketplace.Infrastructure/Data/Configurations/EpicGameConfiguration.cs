using EpicGamesMarketplace.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EpicGamesMarketplace.Infrastructure.Data.Configurations;

public class EpicGameConfiguration : IEntityTypeConfiguration<EpicGame>
{
    public void Configure(EntityTypeBuilder<EpicGame> builder)
    {
        builder.ToTable("EpicGames");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(x => x.EstimatedValue)
            .HasColumnType("decimal(18,2)");

        builder.Property(x => x.OriginalPriceRub)
            .HasColumnType("decimal(18,2)");

        builder.Property(x => x.OriginalPriceUsd)
            .HasColumnType("decimal(18,2)");

        // Relationship with EpicAccountData
        builder.HasOne(x => x.EpicAccountData)
            .WithMany(x => x.EpicGames)
            .HasForeignKey(x => x.EpicAccountDataId)
            .OnDelete(DeleteBehavior.Cascade);

        // Indexes
        builder.HasIndex(x => x.Name);
        builder.HasIndex(x => x.EpicAccountDataId);
    }
}
