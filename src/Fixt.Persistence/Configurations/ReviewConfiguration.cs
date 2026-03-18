using Fixt.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Fixt.Persistence.Configurations;

public class ReviewConfiguration : IEntityTypeConfiguration<Review>
{
    public void Configure(EntityTypeBuilder<Review> builder)
    {
        builder.ToTable("Reviews");

        builder.HasKey(x => x.Id);

        builder.HasIndex(x => x.JobId)
            .IsUnique();

        builder.Property(x => x.Rating)
            .IsRequired();

        builder.Property(x => x.Comment)
            .HasMaxLength(2000);

        builder.Property(x => x.TradieResponse)
            .HasMaxLength(2000);

        builder.HasIndex(x => x.TradieProfileId);

        builder.HasOne(x => x.ClientProfile)
            .WithMany()
            .HasForeignKey(x => x.ClientProfileId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.TradieProfile)
            .WithMany()
            .HasForeignKey(x => x.TradieProfileId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
