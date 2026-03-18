using Fixt.Application.Interfaces.Repositories;
using Fixt.Domain.Entities;
using Fixt.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Fixt.Persistence.Repositories;

public class DisputeRepository : Repository<Dispute>, IDisputeRepository
{
    public DisputeRepository(FixtDbContext context) : base(context)
    {
    }

    public async Task<Dispute?> GetByJobIdAsync(
        Guid jobId,
        CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(d => d.Job)
            .Include(d => d.RaisedByUser)
            .FirstOrDefaultAsync(d => d.JobId == jobId, cancellationToken);
    }

    public async Task<IReadOnlyList<Dispute>> GetByStatusAsync(
        DisputeStatus status,
        CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(d => d.Job)
            .Include(d => d.RaisedByUser)
            .Where(d => d.Status == status)
            .OrderByDescending(d => d.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Dispute>> GetUnassignedAsync(
        CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(d => d.Job)
            .Include(d => d.RaisedByUser)
            .Where(d => d.AssignedToAdminId == null && d.Status == DisputeStatus.Open)
            .OrderBy(d => d.CreatedAt)
            .ToListAsync(cancellationToken);
    }
}
