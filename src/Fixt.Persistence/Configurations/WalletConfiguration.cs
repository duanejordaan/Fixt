using Fixt.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Fixt.Persistence.Configurations;

public class WalletConfiguration : IEntityTypeConfiguration<Wallet>
{
    public void Configure(EntityTypeBuilder<Wallet> builder)
    {
        builder.ToTable("Wallets");

        builder.HasKey(x => x.Id);

        builder.HasIndex(x => x.TradieProfileId)
            .IsUnique();

        builder.Property(x => x.AvailableBalance)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.Property(x => x.PendingBalance)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.Property(x => x.TotalEarnings)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.Property(x => x.TotalWithdrawals)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.Property(x => x.TotalSubcontractorPayouts)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.Property(x => x.FreezeReason)
            .HasMaxLength(500);

        builder.HasMany(x => x.Transactions)
            .WithOne(x => x.Wallet)
            .HasForeignKey(x => x.WalletId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(x => x.Payouts)
            .WithOne(x => x.Wallet)
            .HasForeignKey(x => x.WalletId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
