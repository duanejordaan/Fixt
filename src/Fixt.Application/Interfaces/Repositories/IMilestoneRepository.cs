using Fixt.Domain.Entities;

namespace Fixt.Application.Interfaces.Repositories;

public interface IMilestoneRepository : IRepository<Milestone>
{
    Task<IReadOnlyList<Milestone>> GetByJobIdAsync(Guid jobId, CancellationToken cancellationToken = default);
    Task<Milestone?> GetWithTransactionsAsync(Guid id, CancellationToken cancellationToken = default);
}
