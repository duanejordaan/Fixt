using Fixt.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Fixt.Persistence.Configurations;

public class SubcontractorProfileConfiguration : IEntityTypeConfiguration<SubcontractorProfile>
{
    public void Configure(EntityTypeBuilder<SubcontractorProfile> builder)
    {
        builder.ToTable("SubcontractorProfiles");

        builder.HasKey(x => x.Id);

        builder.HasIndex(x => x.UserId)
            .IsUnique();

        builder.Property(x => x.PrimarySkill)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(x => x.AdditionalSkills)
            .HasMaxLength(500);

        builder.Property(x => x.IdNumber)
            .HasMaxLength(20);

        builder.Property(x => x.BankName)
            .HasMaxLength(100);

        builder.Property(x => x.BankAccountNumber)
            .HasMaxLength(20);

        builder.Property(x => x.BankBranchCode)
            .HasMaxLength(10);

        builder.Property(x => x.BankAccountType)
            .HasMaxLength(20);

        builder.Property(x => x.EWalletNumber)
            .HasMaxLength(20);
    }
}
