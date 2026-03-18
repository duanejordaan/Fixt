using Fixt.Application.Interfaces.Repositories;
using Fixt.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Fixt.Persistence.Repositories;

public class ClientProfileRepository : Repository<ClientProfile>, IClientProfileRepository
{
    public ClientProfileRepository(FixtDbContext context) : base(context)
    {
    }

    public async Task<ClientProfile?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(p => p.User)
            .FirstOrDefaultAsync(p => p.UserId == userId, cancellationToken);
    }

    public async Task<ClientProfile?> GetWithJobsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(p => p.User)
            .Include(p => p.Jobs.OrderByDescending(j => j.CreatedAt))
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
    }
}
