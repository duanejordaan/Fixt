using Fixt.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Fixt.Persistence.Configurations;

public class DisputeConfiguration : IEntityTypeConfiguration<Dispute>
{
    public void Configure(EntityTypeBuilder<Dispute> builder)
    {
        builder.ToTable("Disputes");

        builder.HasKey(x => x.Id);

        builder.HasIndex(x => x.JobId)
            .IsUnique();

        builder.Property(x => x.Category)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(x => x.Description)
            .IsRequired()
            .HasMaxLength(4000);

        builder.Property(x => x.DesiredResolution)
            .HasMaxLength(2000);

        builder.Property(x => x.EvidenceUrls)
            .HasMaxLength(4000);

        builder.Property(x => x.Resolution)
            .HasMaxLength(500);

        builder.Property(x => x.ResolutionNotes)
            .HasMaxLength(2000);

        builder.HasIndex(x => x.Status);

        builder.HasOne(x => x.RaisedByUser)
            .WithMany()
            .HasForeignKey(x => x.RaisedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.AssignedToAdmin)
            .WithMany()
            .HasForeignKey(x => x.AssignedToAdminId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
