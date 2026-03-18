using Fixt.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Fixt.Persistence.Configurations;

public class ConversationConfiguration : IEntityTypeConfiguration<Conversation>
{
    public void Configure(EntityTypeBuilder<Conversation> builder)
    {
        builder.ToTable("Conversations");

        builder.HasKey(c => c.Id);

        // Index for efficient queries
        builder.HasIndex(c => new { c.ClientUserId, c.LastMessageAt });
        builder.HasIndex(c => new { c.TradieUserId, c.LastMessageAt });
        builder.HasIndex(c => new { c.JobId, c.ClientUserId, c.TradieUserId }).IsUnique();

        // Relationships
        builder.HasOne(c => c.Job)
            .WithMany()
            .HasForeignKey(c => c.JobId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(c => c.ClientUser)
            .WithMany()
            .HasForeignKey(c => c.ClientUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(c => c.TradieUser)
            .WithMany()
            .HasForeignKey(c => c.TradieUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(c => c.Messages)
            .WithOne(m => m.Conversation)
            .HasForeignKey(m => m.ConversationId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
