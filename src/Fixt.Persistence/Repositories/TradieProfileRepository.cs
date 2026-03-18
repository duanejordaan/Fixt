using Fixt.Application.Common;
using Fixt.Application.Interfaces.Repositories;
using Fixt.Domain.Entities;
using Fixt.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Fixt.Persistence.Repositories;

public class TradieProfileRepository : Repository<TradieProfile>, ITradieProfileRepository
{
    public TradieProfileRepository(FixtDbContext context) : base(context)
    {
    }

    public async Task<TradieProfile?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(p => p.User)
            .FirstOrDefaultAsync(p => p.UserId == userId, cancellationToken);
    }

    public async Task<TradieProfile?> GetWithWalletAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(p => p.User)
            .Include(p => p.Wallet)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
    }

    public async Task<TradieProfile?> GetWithQuotesAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(p => p.User)
            .Include(p => p.Quotes.OrderByDescending(q => q.CreatedAt))
                .ThenInclude(q => q.Job)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
    }

    public async Task<PagedResult<TradieProfile>> SearchAsync(
        string? trade,
        string? location,
        VerificationStatus? status,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var query = DbSet
            .Include(p => p.User)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(trade))
        {
            query = query.Where(p => 
                p.PrimaryTrade.Contains(trade) || 
                (p.AdditionalTrades != null && p.AdditionalTrades.Contains(trade)));
        }

        if (!string.IsNullOrWhiteSpace(location))
        {
            query = query.Where(p => 
                p.ServiceAreas != null && p.ServiceAreas.Contains(location));
        }

        if (status.HasValue)
        {
            query = query.Where(p => p.VerificationStatus == status.Value);
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(p => p.AverageRating)
            .ThenByDescending(p => p.CompletedJobs)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<TradieProfile>(items, totalCount, page, pageSize);
    }

    /// <summary>
    /// Find tradies who match job criteria for notifications.
    /// </summary>
    public async Task<IReadOnlyList<TradieProfile>> FindMatchingTradiesAsync(
        string jobCategory,
        string jobCity,
        CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(p => p.User)
            .Where(p => p.VerificationStatus == VerificationStatus.Verified)
            .Where(p => 
                p.PrimaryTrade == jobCategory || 
                (p.AdditionalTrades != null && p.AdditionalTrades.Contains(jobCategory)))
            .Where(p => 
                p.ServiceAreas != null && p.ServiceAreas.Contains(jobCity))
            .ToListAsync(cancellationToken);
    }
}
