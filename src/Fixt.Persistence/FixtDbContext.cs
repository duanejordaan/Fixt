using Fixt.Application.Interfaces.Services;
using Fixt.Domain.Common;
using Fixt.Domain.Entities;
using Fixt.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Fixt.Persistence;

public class FixtDbContext : IdentityDbContext<ApplicationUser, ApplicationRole, Guid>
{
    private readonly ICurrentUserService? _currentUserService;
    private readonly IDateTimeService? _dateTimeService;

    public FixtDbContext(DbContextOptions<FixtDbContext> options)
        : base(options)
    {
    }

    public FixtDbContext(
        DbContextOptions<FixtDbContext> options,
        ICurrentUserService currentUserService,
        IDateTimeService dateTimeService)
        : base(options)
    {
        _currentUserService = currentUserService;
        _dateTimeService = dateTimeService;
    }

    // Domain entities
    public DbSet<User> DomainUsers => Set<User>();
    public DbSet<ClientProfile> ClientProfiles => Set<ClientProfile>();
    public DbSet<TradieProfile> TradieProfiles => Set<TradieProfile>();
    public DbSet<SubcontractorProfile> SubcontractorProfiles => Set<SubcontractorProfile>();
    public DbSet<Job> Jobs => Set<Job>();
    public DbSet<Quote> Quotes => Set<Quote>();
    public DbSet<Milestone> Milestones => Set<Milestone>();
    public DbSet<EscrowAccount> EscrowAccounts => Set<EscrowAccount>();
    public DbSet<Wallet> Wallets => Set<Wallet>();
    public DbSet<Transaction> Transactions => Set<Transaction>();
    public DbSet<Payout> Payouts => Set<Payout>();
    public DbSet<Review> Reviews => Set<Review>();
    public DbSet<Dispute> Disputes => Set<Dispute>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<Conversation> Conversations => Set<Conversation>();
    public DbSet<Message> Messages => Set<Message>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Apply all configurations from this assembly
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(FixtDbContext).Assembly);

        // Configure Identity table names (optional: customize if needed)
        modelBuilder.Entity<ApplicationUser>().ToTable("AspNetUsers");
        modelBuilder.Entity<ApplicationRole>().ToTable("AspNetRoles");
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        foreach (var entry in ChangeTracker.Entries<AuditableEntity>())
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    entry.Entity.CreatedAt = _dateTimeService?.UtcNow ?? DateTime.UtcNow;
                    entry.Entity.CreatedBy = _currentUserService?.UserId;
                    break;
                case EntityState.Modified:
                    entry.Entity.ModifiedAt = _dateTimeService?.UtcNow ?? DateTime.UtcNow;
                    entry.Entity.ModifiedBy = _currentUserService?.UserId;
                    break;
            }
        }

        return base.SaveChangesAsync(cancellationToken);
    }
}
