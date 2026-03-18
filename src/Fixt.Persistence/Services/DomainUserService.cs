using Fixt.Application.Common;
using Fixt.Application.Interfaces.Services;
using Fixt.Domain.Entities;

namespace Fixt.Persistence.Services;

/// <summary>
/// Service for managing domain User entities.
/// </summary>
public class DomainUserService : IDomainUserService
{
    private readonly FixtDbContext _context;

    public DomainUserService(FixtDbContext context)
    {
        _context = context;
    }

    public async Task<Result<User>> CreateDomainUserAsync(
        Guid userId,
        string email,
        string firstName,
        string lastName,
        string? phoneNumber,
        CancellationToken cancellationToken = default)
    {
        var domainUser = new User
        {
            Id = userId,
            Email = email,
            FirstName = firstName,
            LastName = lastName,
            PhoneNumber = phoneNumber,
            IsActive = true,
            EmailConfirmed = false
        };

        await _context.DomainUsers.AddAsync(domainUser, cancellationToken);

        // Auto-create a ClientProfile so the user can post jobs immediately
        var clientProfile = new ClientProfile
        {
            UserId = userId
        };

        await _context.Set<ClientProfile>().AddAsync(clientProfile, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success(domainUser);
    }

    public async Task<Result> UpdateLastLoginAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var domainUser = await _context.DomainUsers.FindAsync(new object[] { userId }, cancellationToken);
        if (domainUser != null)
        {
            domainUser.LastLoginAt = DateTime.UtcNow;
            await _context.SaveChangesAsync(cancellationToken);
        }

        return Result.Success();
    }

    public async Task<Result> ConfirmEmailAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var domainUser = await _context.DomainUsers.FindAsync(new object[] { userId }, cancellationToken);
        if (domainUser != null)
        {
            domainUser.EmailConfirmed = true;
            await _context.SaveChangesAsync(cancellationToken);
        }

        return Result.Success();
    }
}
