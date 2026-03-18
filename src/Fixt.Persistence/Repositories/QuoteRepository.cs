using Fixt.Application.Interfaces.Repositories;
using Fixt.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Fixt.Persistence.Repositories;

public class QuoteRepository : Repository<Quote>, IQuoteRepository
{
    public QuoteRepository(FixtDbContext context) : base(context)
    {
    }

    public async Task<Quote?> GetWithMilestonesAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(q => q.TradieProfile)
                .ThenInclude(p => p.User)
            .Include(q => q.Job)
            .Include(q => q.ProposedMilestones.OrderBy(m => m.Order))
            .FirstOrDefaultAsync(q => q.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<Quote>> GetByJobIdAsync(Guid jobId, CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(q => q.TradieProfile)
                .ThenInclude(p => p.User)
            .Where(q => q.JobId == jobId)
            .OrderByDescending(q => q.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Quote>> GetByTradieIdAsync(
        Guid tradieProfileId, 
        CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(q => q.Job)
            .Where(q => q.TradieProfileId == tradieProfileId)
            .OrderByDescending(q => q.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> HasTradieQuotedAsync(
        Guid jobId, 
        Guid tradieProfileId, 
        CancellationToken cancellationToken = default)
    {
        return await DbSet
            .AnyAsync(q => q.JobId == jobId && q.TradieProfileId == tradieProfileId, cancellationToken);
    }
}
