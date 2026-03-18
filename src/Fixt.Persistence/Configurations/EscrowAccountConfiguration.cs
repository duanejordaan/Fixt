using Fixt.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Fixt.Persistence.Configurations;

public class EscrowAccountConfiguration : IEntityTypeConfiguration<EscrowAccount>
{
    public void Configure(EntityTypeBuilder<EscrowAccount> builder)
    {
        builder.ToTable("EscrowAccounts");

        builder.HasKey(x => x.Id);

        builder.HasIndex(x => x.JobId)
            .IsUnique();

        builder.Property(x => x.TotalAmount)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.Property(x => x.FundedAmount)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.Property(x => x.ReleasedAmount)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.Property(x => x.RefundedAmount)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.Property(x => x.HeldAmount)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.Ignore(x => x.IsFullyFunded);
        builder.Ignore(x => x.IsClosed);

        builder.HasMany(x => x.Transactions)
            .WithOne(x => x.EscrowAccount)
            .HasForeignKey(x => x.EscrowAccountId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
