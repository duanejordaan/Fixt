using Fixt.Application.Interfaces.Repositories;
using Fixt.Application.Interfaces.Services;
using Fixt.Infrastructure.Identity;
using Fixt.Persistence.Repositories;
using Fixt.Persistence.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Fixt.Persistence;

public static class DependencyInjection
{
    public static IServiceCollection AddPersistence(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<FixtDbContext>(options =>
            options.UseSqlServer(
                configuration.GetConnectionString("DefaultConnection"),
                b => b.MigrationsAssembly(typeof(FixtDbContext).Assembly.FullName)));

        // Identity Core (without default cookie authentication)
        services.AddIdentityCore<ApplicationUser>(options =>
        {
            // Password settings
            options.Password.RequiredLength = 8;
            options.Password.RequireDigit = true;
            options.Password.RequireLowercase = true;
            options.Password.RequireUppercase = true;
            options.Password.RequireNonAlphanumeric = true;

            // Lockout settings
            options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
            options.Lockout.MaxFailedAccessAttempts = 5;
            options.Lockout.AllowedForNewUsers = true;

            // User settings
            options.User.RequireUniqueEmail = true;

            // SignIn settings
            options.SignIn.RequireConfirmedEmail = false; // Set to true in production
        })
        .AddRoles<ApplicationRole>()
        .AddEntityFrameworkStores<FixtDbContext>()
        .AddSignInManager()
        .AddDefaultTokenProviders();

        // Register repositories
        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IJobRepository, JobRepository>();
        services.AddScoped<IWalletRepository, WalletRepository>();
        services.AddScoped<ITransactionRepository, TransactionRepository>();
        services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
        services.AddScoped<IClientProfileRepository, ClientProfileRepository>();
        services.AddScoped<ITradieProfileRepository, TradieProfileRepository>();
        services.AddScoped<ISubcontractorProfileRepository, SubcontractorProfileRepository>();
        services.AddScoped<INotificationRepository, NotificationRepository>();
        services.AddScoped<IQuoteRepository, QuoteRepository>();
        services.AddScoped<IConversationRepository, ConversationRepository>();
        services.AddScoped<IMessageRepository, MessageRepository>();
        services.AddScoped<IEscrowAccountRepository, EscrowAccountRepository>();
        services.AddScoped<IPayoutRepository, PayoutRepository>();
        services.AddScoped<IMilestoneRepository, MilestoneRepository>();
        services.AddScoped<IDisputeRepository, DisputeRepository>();
        services.AddScoped<IReviewRepository, ReviewRepository>();

        // Unit of Work
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        // Domain services
        services.AddScoped<IDomainUserService, DomainUserService>();

        // Application services (that need DB access)
        services.AddScoped<IProfileService, ProfileService>();
        services.AddScoped<INotificationService, NotificationService>();
        services.AddScoped<IJobService, JobService>();
        services.AddScoped<IQuoteService, QuoteService>();
        services.AddScoped<IMessageService, MessageService>();
        
        // Phase 2: Payments Core services
        services.AddScoped<IWalletService, WalletService>();
        services.AddScoped<IEscrowService, EscrowService>();

        // Phase 3: Milestones & Partial Releases
        services.AddScoped<IMilestoneService, MilestoneService>();

        // Phase 4: Reviews & Trust
        services.AddScoped<IReviewService, ReviewService>();

        return services;
    }
}
