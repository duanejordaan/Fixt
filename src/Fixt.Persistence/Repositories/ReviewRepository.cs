using Fixt.Application.Interfaces.Repositories;
using Fixt.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Fixt.Persistence.Repositories;

public class ReviewRepository : Repository<Review>, IReviewRepository
{
    public ReviewRepository(FixtDbContext context) : base(context)
    {
    }

    public async Task<Review?> GetByJobIdAsync(
        Guid jobId,
        CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(r => r.Job)
            .Include(r => r.ClientProfile)
            .Include(r => r.TradieProfile)
            .FirstOrDefaultAsync(r => r.JobId == jobId, cancellationToken);
    }

    public async Task<IReadOnlyList<Review>> GetByTradieIdAsync(
        Guid tradieProfileId,
        CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(r => r.Job)
            .Include(r => r.ClientProfile)
            .Where(r => r.TradieProfileId == tradieProfileId && r.IsVisible)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<(decimal Average, int Count)> GetTradieRatingAsync(
        Guid tradieProfileId,
        CancellationToken cancellationToken = default)
    {
        var reviews = await DbSet
            .Where(r => r.TradieProfileId == tradieProfileId && r.IsVisible)
            .ToListAsync(cancellationToken);

        if (reviews.Count == 0)
            return (0m, 0);

        var average = (decimal)reviews.Average(r => r.Rating);
        return (Math.Round(average, 2), reviews.Count);
    }
}
