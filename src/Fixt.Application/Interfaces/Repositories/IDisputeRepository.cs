using Fixt.Domain.Entities;
using Fixt.Domain.Enums;

namespace Fixt.Application.Interfaces.Repositories;

public interface IDisputeRepository : IRepository<Dispute>
{
    Task<Dispute?> GetByJobIdAsync(Guid jobId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Dispute>> GetByStatusAsync(DisputeStatus status, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Dispute>> GetUnassignedAsync(CancellationToken cancellationToken = default);
}
