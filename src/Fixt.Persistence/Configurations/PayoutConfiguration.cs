using Fixt.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Fixt.Persistence.Configurations;

public class PayoutConfiguration : IEntityTypeConfiguration<Payout>
{
    public void Configure(EntityTypeBuilder<Payout> builder)
    {
        builder.ToTable("Payouts");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Amount)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.Property(x => x.FeeAmount)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.Property(x => x.NetAmount)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.Property(x => x.BankName)
            .HasMaxLength(100);

        builder.Property(x => x.BankAccountNumber)
            .HasMaxLength(20);

        builder.Property(x => x.BankBranchCode)
            .HasMaxLength(10);

        builder.Property(x => x.BankAccountHolderName)
            .HasMaxLength(200);

        builder.Property(x => x.EWalletNumber)
            .HasMaxLength(20);

        builder.Property(x => x.ExternalReference)
            .HasMaxLength(100);

        builder.Property(x => x.Description)
            .HasMaxLength(500);

        builder.Property(x => x.FailureReason)
            .HasMaxLength(500);

        builder.HasIndex(x => x.Status);
        builder.HasIndex(x => x.CreatedAt);

        builder.HasOne(x => x.SubcontractorProfile)
            .WithMany()
            .HasForeignKey(x => x.SubcontractorProfileId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
