using Fixt.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Fixt.Persistence.Configurations;

public class TransactionConfiguration : IEntityTypeConfiguration<Transaction>
{
    public void Configure(EntityTypeBuilder<Transaction> builder)
    {
        builder.ToTable("Transactions");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.ReferenceNumber)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasIndex(x => x.ReferenceNumber)
            .IsUnique();

        builder.Property(x => x.Amount)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.Property(x => x.Currency)
            .IsRequired()
            .HasMaxLength(3)
            .HasDefaultValue("ZAR");

        builder.Property(x => x.Description)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(x => x.ExternalReference)
            .HasMaxLength(100);

        builder.Property(x => x.BalanceAfter)
            .HasPrecision(18, 2);

        builder.Property(x => x.Metadata)
            .HasMaxLength(4000);

        builder.HasIndex(x => x.Type);
        builder.HasIndex(x => x.CreatedAt);

        builder.HasOne(x => x.Milestone)
            .WithMany()
            .HasForeignKey(x => x.MilestoneId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(x => x.Payout)
            .WithMany(x => x.Transactions)
            .HasForeignKey(x => x.PayoutId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(x => x.ReversedTransaction)
            .WithMany()
            .HasForeignKey(x => x.ReversedTransactionId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}
