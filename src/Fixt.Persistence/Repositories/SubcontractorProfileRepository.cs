using Fixt.Application.Interfaces.Repositories;
using Fixt.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Fixt.Persistence.Repositories;

public class SubcontractorProfileRepository : Repository<SubcontractorProfile>, ISubcontractorProfileRepository
{
    public SubcontractorProfileRepository(FixtDbContext context) : base(context)
    {
    }

    public async Task<SubcontractorProfile?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(p => p.User)
            .Include(p => p.InvitedByTradie)
            .FirstOrDefaultAsync(p => p.UserId == userId, cancellationToken);
    }

    public async Task<IReadOnlyList<SubcontractorProfile>> GetByTradieIdAsync(
        Guid tradieId, 
        CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(p => p.User)
            .Where(p => p.InvitedByTradieId == tradieId)
            .OrderBy(p => p.User.FirstName)
            .ThenBy(p => p.User.LastName)
            .ToListAsync(cancellationToken);
    }
}
