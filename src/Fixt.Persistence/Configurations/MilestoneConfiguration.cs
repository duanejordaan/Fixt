using Fixt.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Fixt.Persistence.Configurations;

public class MilestoneConfiguration : IEntityTypeConfiguration<Milestone>
{
    public void Configure(EntityTypeBuilder<Milestone> builder)
    {
        builder.ToTable("Milestones");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Title)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(x => x.Description)
            .IsRequired()
            .HasMaxLength(2000);

        builder.Property(x => x.Amount)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.Property(x => x.CompletionNotes)
            .HasMaxLength(2000);

        builder.Property(x => x.RejectionReason)
            .HasMaxLength(500);

        builder.Property(x => x.EvidenceUrls)
            .HasMaxLength(4000);

        builder.HasIndex(x => new { x.JobId, x.Order });

        // Index for auto-approval background job query
        builder.HasIndex(x => new { x.Status, x.AutoApprovalDeadline })
            .HasFilter("[Status] = 2 AND [AutoApprovalDeadline] IS NOT NULL");
    }
}
