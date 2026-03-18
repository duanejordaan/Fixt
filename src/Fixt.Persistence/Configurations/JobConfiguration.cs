using Fixt.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Fixt.Persistence.Configurations;

public class JobConfiguration : IEntityTypeConfiguration<Job>
{
    public void Configure(EntityTypeBuilder<Job> builder)
    {
        builder.ToTable("Jobs");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Title)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(x => x.Description)
            .IsRequired()
            .HasMaxLength(4000);

        builder.Property(x => x.Category)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(x => x.Address)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(x => x.City)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(x => x.Province)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(x => x.PostalCode)
            .HasMaxLength(10);

        builder.Property(x => x.Latitude);
        builder.Property(x => x.Longitude);

        builder.Property(x => x.GooglePlaceId)
            .HasMaxLength(300);

        builder.Property(x => x.BudgetMin)
            .HasPrecision(18, 2);

        builder.Property(x => x.BudgetMax)
            .HasPrecision(18, 2);

        builder.Property(x => x.Urgency)
            .HasMaxLength(50);

        builder.HasIndex(x => x.Status);
        builder.HasIndex(x => x.Category);
        builder.HasIndex(x => x.City);
        builder.HasIndex(x => x.PublishedAt);

        builder.HasMany(x => x.Quotes)
            .WithOne(x => x.Job)
            .HasForeignKey(x => x.JobId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(x => x.Milestones)
            .WithOne(x => x.Job)
            .HasForeignKey(x => x.JobId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.EscrowAccount)
            .WithOne(x => x.Job)
            .HasForeignKey<EscrowAccount>(x => x.JobId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Review)
            .WithOne(x => x.Job)
            .HasForeignKey<Review>(x => x.JobId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Dispute)
            .WithOne(x => x.Job)
            .HasForeignKey<Dispute>(x => x.JobId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.AcceptedQuote)
            .WithMany()
            .HasForeignKey(x => x.AcceptedQuoteId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}
