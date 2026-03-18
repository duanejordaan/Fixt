using Fixt.Domain.Entities;
using Fixt.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Fixt.Persistence;

/// <summary>
/// Seeds initial data like roles and demo users into the database.
/// </summary>
public static class DataSeeder
{
    public static async Task SeedRolesAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<ApplicationRole>>();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<FixtDbContext>>();

        string[] roles = { "Client", "Tradie", "Subcontractor", "Admin" };

        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                var result = await roleManager.CreateAsync(new ApplicationRole(role)
                {
                    Description = GetRoleDescription(role)
                });

                if (result.Succeeded)
                {
                    logger.LogInformation("Created role: {Role}", role);
                }
                else
                {
                    logger.LogError("Failed to create role {Role}: {Errors}", 
                        role, 
                        string.Join(", ", result.Errors.Select(e => e.Description)));
                }
            }
        }
    }

    /// <summary>
    /// Seeds demo users for testing purposes.
    /// </summary>
    public static async Task SeedDemoUsersAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var dbContext = scope.ServiceProvider.GetRequiredService<FixtDbContext>();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<FixtDbContext>>();

        var demoUsers = new[]
        {
            new { Email = "client@fixt.co.za", Password = "Password123!", FirstName = "Demo", LastName = "Client", Role = "Client" },
            new { Email = "tradie@fixt.co.za", Password = "Password123!", FirstName = "Demo", LastName = "Tradie", Role = "Tradie" },
            new { Email = "admin@fixt.co.za", Password = "Password123!", FirstName = "Demo", LastName = "Admin", Role = "Admin" },
        };

        foreach (var demoUser in demoUsers)
        {
            var existingUser = await userManager.FindByEmailAsync(demoUser.Email);
            if (existingUser == null)
            {
                var user = new ApplicationUser
                {
                    UserName = demoUser.Email,
                    Email = demoUser.Email,
                    FirstName = demoUser.FirstName,
                    LastName = demoUser.LastName,
                    EmailConfirmed = true, // Pre-confirm for demo
                    IsActive = true,
                };

                var result = await userManager.CreateAsync(user, demoUser.Password);
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(user, demoUser.Role);
                    logger.LogInformation("Created demo user: {Email} with role {Role}", demoUser.Email, demoUser.Role);
                    existingUser = user;
                }
                else
                {
                    logger.LogError("Failed to create demo user {Email}: {Errors}",
                        demoUser.Email,
                        string.Join(", ", result.Errors.Select(e => e.Description)));
                    continue;
                }
            }
            else
            {
                logger.LogInformation("Demo user already exists: {Email}", demoUser.Email);
            }

            // Ensure domain User entity exists (DataSeeder previously only created Identity users)
            var domainUser = await dbContext.DomainUsers.FindAsync(existingUser.Id);
            if (domainUser == null)
            {
                domainUser = new User
                {
                    Id = existingUser.Id,
                    Email = existingUser.Email!,
                    FirstName = existingUser.FirstName,
                    LastName = existingUser.LastName,
                    PhoneNumber = existingUser.PhoneNumber,
                    IsActive = true,
                    EmailConfirmed = existingUser.EmailConfirmed
                };
                await dbContext.DomainUsers.AddAsync(domainUser);
                await dbContext.SaveChangesAsync();
                logger.LogInformation("Created domain user for: {Email}", demoUser.Email);
            }

            // Ensure ClientProfile exists for Client role users
            if (demoUser.Role == "Client")
            {
                var clientProfile = await dbContext.Set<ClientProfile>()
                    .FirstOrDefaultAsync(cp => cp.UserId == existingUser.Id);
                if (clientProfile == null)
                {
                    clientProfile = new ClientProfile { UserId = existingUser.Id };
                    await dbContext.Set<ClientProfile>().AddAsync(clientProfile);
                    await dbContext.SaveChangesAsync();
                    logger.LogInformation("Created client profile for: {Email}", demoUser.Email);
                }
            }
        }
    }

    private static string GetRoleDescription(string role) => role switch
    {
        "Client" => "Posts jobs, funds escrow, approves milestones, releases payments",
        "Tradie" => "Licensed service provider, receives jobs, manages subcontractors",
        "Subcontractor" => "Invited by tradie, completes assigned tasks, never interacts with client",
        "Admin" => "Platform administrator with full access",
        _ => string.Empty
    };
}
