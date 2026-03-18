using Fixt.Application.Interfaces.Repositories;
using Fixt.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Fixt.Persistence.Repositories;

public class MilestoneRepository : Repository<Milestone>, IMilestoneRepository
{
    public MilestoneRepository(FixtDbContext context) : base(context)
    {
    }

    public async Task<IReadOnlyList<Milestone>> GetByJobIdAsync(
        Guid jobId,
        CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Where(m => m.JobId == jobId)
            .OrderBy(m => m.Order)
            .ToListAsync(cancellationToken);
    }

    public async Task<Milestone?> GetWithTransactionsAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(m => m.Job)
            .Include(m => m.Quote)
            .FirstOrDefaultAsync(m => m.Id == id, cancellationToken);
    }
}
