using Fixt.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Fixt.Persistence.Configurations;

public class TradieProfileConfiguration : IEntityTypeConfiguration<TradieProfile>
{
    public void Configure(EntityTypeBuilder<TradieProfile> builder)
    {
        builder.ToTable("TradieProfiles");

        builder.HasKey(x => x.Id);

        builder.HasIndex(x => x.UserId)
            .IsUnique();

        builder.Property(x => x.BusinessName)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(x => x.RegistrationNumber)
            .HasMaxLength(50);

        builder.Property(x => x.PrimaryTrade)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(x => x.AdditionalTrades)
            .HasMaxLength(500);

        builder.Property(x => x.Description)
            .HasMaxLength(2000);

        builder.Property(x => x.ServiceAreas)
            .HasMaxLength(500);

        builder.Property(x => x.AverageRating)
            .HasPrecision(3, 2);

        builder.HasOne(x => x.Wallet)
            .WithOne(x => x.TradieProfile)
            .HasForeignKey<Wallet>(x => x.TradieProfileId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(x => x.Quotes)
            .WithOne(x => x.TradieProfile)
            .HasForeignKey(x => x.TradieProfileId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(x => x.Subcontractors)
            .WithOne(x => x.InvitedByTradie)
            .HasForeignKey(x => x.InvitedByTradieId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
