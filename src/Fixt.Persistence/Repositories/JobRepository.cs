using Fixt.Application.Common;
using Fixt.Application.Interfaces.Repositories;
using Fixt.Domain.Entities;
using Fixt.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Fixt.Persistence.Repositories;

public class JobRepository : Repository<Job>, IJobRepository
{
    public JobRepository(FixtDbContext context) : base(context)
    {
    }

    public async Task<Job?> GetWithQuotesAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(j => j.Quotes)
                .ThenInclude(q => q.TradieProfile)
            .FirstOrDefaultAsync(j => j.Id == id, cancellationToken);
    }

    public async Task<Job?> GetWithMilestonesAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(j => j.Milestones.OrderBy(m => m.Order))
            .FirstOrDefaultAsync(j => j.Id == id, cancellationToken);
    }

    public async Task<Job?> GetWithEscrowAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(j => j.EscrowAccount)
                .ThenInclude(e => e!.Transactions)
            .FirstOrDefaultAsync(j => j.Id == id, cancellationToken);
    }

    public async Task<Job?> GetFullDetailsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(j => j.ClientProfile)
                .ThenInclude(c => c.User)
            .Include(j => j.Quotes)
                .ThenInclude(q => q.TradieProfile)
            .Include(j => j.Milestones.OrderBy(m => m.Order))
            .Include(j => j.EscrowAccount)
            .Include(j => j.AcceptedQuote)
            .FirstOrDefaultAsync(j => j.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<Job>> GetByClientIdAsync(
        Guid clientProfileId,
        CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Where(j => j.ClientProfileId == clientProfileId)
            .OrderByDescending(j => j.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<PagedResult<Job>> SearchAsync(
        string? category,
        string? location,
        JobStatus? status,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var query = DbSet.AsQueryable();

        if (!string.IsNullOrWhiteSpace(category))
            query = query.Where(j => j.Category == category);

        if (!string.IsNullOrWhiteSpace(location))
            query = query.Where(j => j.City.Contains(location) || j.Province.Contains(location));

        if (status.HasValue)
            query = query.Where(j => j.Status == status.Value);

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(j => j.PublishedAt ?? j.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<Job>(items, totalCount, page, pageSize);
    }
}
