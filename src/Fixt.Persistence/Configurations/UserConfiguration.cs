using Fixt.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Fixt.Persistence.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("Users");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Email)
            .IsRequired()
            .HasMaxLength(256);

        builder.HasIndex(x => x.Email)
            .IsUnique();

        builder.Property(x => x.FirstName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(x => x.LastName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(x => x.PhoneNumber)
            .HasMaxLength(20);

        builder.Ignore(x => x.FullName);

        // One-to-one relationships with profiles
        builder.HasOne(x => x.ClientProfile)
            .WithOne(x => x.User)
            .HasForeignKey<ClientProfile>(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.TradieProfile)
            .WithOne(x => x.User)
            .HasForeignKey<TradieProfile>(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.SubcontractorProfile)
            .WithOne(x => x.User)
            .HasForeignKey<SubcontractorProfile>(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
