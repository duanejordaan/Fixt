using Fixt.Application.Interfaces.Repositories;
using Fixt.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Fixt.Persistence.Repositories;

public class RefreshTokenRepository : Repository<RefreshToken>, IRefreshTokenRepository
{
    public RefreshTokenRepository(FixtDbContext context) : base(context)
    {
    }

    public async Task<RefreshToken?> GetByTokenAsync(string hashedToken, CancellationToken cancellationToken = default)
    {
        return await DbSet
            .FirstOrDefaultAsync(t => t.Token == hashedToken, cancellationToken);
    }

    public async Task<IReadOnlyList<RefreshToken>> GetActiveByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Where(t => t.UserId == userId && t.RevokedAt == null)
            .ToListAsync(cancellationToken);
    }

    public async Task RevokeAllUserTokensAsync(Guid userId, string reason, string? ipAddress, CancellationToken cancellationToken = default)
    {
        var activeTokens = await DbSet
            .Where(t => t.UserId == userId && t.RevokedAt == null)
            .ToListAsync(cancellationToken);

        foreach (var token in activeTokens)
        {
            token.RevokedAt = DateTime.UtcNow;
            token.RevokedByIp = ipAddress;
            token.ReasonRevoked = reason;
        }

        await Context.SaveChangesAsync(cancellationToken);
    }

    public async Task AddAndSaveAsync(RefreshToken token, CancellationToken cancellationToken = default)
    {
        await DbSet.AddAsync(token, cancellationToken);
        await Context.SaveChangesAsync(cancellationToken);
    }
}
